-- energy_dashboard_mysql.sql
-- Schema + seeds for Energy Dashboard (MySQL / MariaDB)
-- Charset
SET NAMES utf8mb4;
SET time_zone = '+00:00';

-- 1) Database
CREATE DATABASE IF NOT EXISTS energy_dashboard
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
USE energy_dashboard;

-- 2) Clean existing (optional)
SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS Logs;
DROP TABLE IF EXISTS Modules;
DROP TABLE IF EXISTS Technicians;
DROP TABLE IF EXISTS Notes;
DROP TABLE IF EXISTS Screens;
SET FOREIGN_KEY_CHECKS = 1;

-- 3) Core tables
CREATE TABLE Screens (
  Id        VARCHAR(50) PRIMARY KEY,
  Name      VARCHAR(255) NOT NULL,
  Location  VARCHAR(255)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Modules: surrogate PK + unique(ScreenId, Id)
CREATE TABLE Modules (
  ModuleKey INT AUTO_INCREMENT PRIMARY KEY,
  ScreenId  VARCHAR(50) NOT NULL,
  Id        VARCHAR(50) NOT NULL,   -- e.g. R1-M1
  Status    VARCHAR(50) DEFAULT 'Unknown',
  CONSTRAINT UX_Modules_ScreenId_Id UNIQUE (ScreenId, Id),
  CONSTRAINT FK_Mod_Screen FOREIGN KEY (ScreenId) REFERENCES Screens(Id) ON DELETE CASCADE
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Dropdown sources
CREATE TABLE Technicians (
  TechnicianId INT AUTO_INCREMENT PRIMARY KEY,
  Name         VARCHAR(150) NOT NULL,
  IsActive     TINYINT(1) NOT NULL DEFAULT 1
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE TABLE Notes (
  NoteId INT AUTO_INCREMENT PRIMARY KEY,
  Text   VARCHAR(255) NOT NULL,
  IsActive TINYINT(1) NOT NULL DEFAULT 1
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- Logs
CREATE TABLE Logs (
  LogId        INT AUTO_INCREMENT PRIMARY KEY,
  ModuleKey    INT NOT NULL,
  Date         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  TechnicianId INT NULL,
  NoteId       INT NULL,
  Solution     TEXT,
  CONSTRAINT FK_Logs_Mod FOREIGN KEY (ModuleKey) REFERENCES Modules(ModuleKey) ON DELETE CASCADE,
  CONSTRAINT FK_Logs_Tech FOREIGN KEY (TechnicianId) REFERENCES Technicians(TechnicianId) ON DELETE SET NULL,
  CONSTRAINT FK_Logs_Note FOREIGN KEY (NoteId) REFERENCES Notes(NoteId) ON DELETE SET NULL
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- 4) Seed data
INSERT IGNORE INTO Screens (Id, Name, Location) VALUES
('Energy001', 'ED001 - عبدون نزول السفارة السورية', ''),
('Energy002', 'ED002 - الدوار الخامس', ''),
('Energy003', 'ED003 - فندق سانت ريجس', ''),
('Energy004', 'ED004 - سيتي سنتر جبل عمان', ''),
('Energy005', 'ED005 - شارع الملكة نور مستشفى الأردن', ''),
('Energy006', 'ED006 - دوار الكيلو', ''),
('Energy007', 'ED007 - دوار الداخلية', ''),
('Energy008', 'ED008 - تقاطع وادي صقرا', ''),
('Energy009', 'ED009 - عبدون حديقة بنك الإسكان', ''),
('Energy010', 'ED010 - عبدون كويكساند جيم', ''),
('Energy011', 'ED011 - الدوار السادس', ''),
('Energy012', 'ED012 - الدوار الثامن', '');

INSERT IGNORE INTO Technicians (Name) VALUES
('غير محدد'),
('عبدالله'), ('أحمد'), ('محمد'), ('رامي'), ('ليث'), ('حمزة');

INSERT IGNORE INTO Notes (Text) VALUES
('بدون ملاحظة'),
('تبديل مزود طاقة'),
('إعادة تشغيل'),
('تثبيت كابل/شبكة'),
('تنظيف الوحدة'),
('تحديث سوفتوير'),
('تم الحل - متابع');

-- 5) Generate Modules (12×8) for ALL screens
INSERT IGNORE INTO Modules (ScreenId, Id, Status)
SELECT s.Id, CONCAT('R', r.n, '-M', m.n), 'Unknown'
FROM Screens s
CROSS JOIN (
  SELECT 1 n UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
  UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
) r
CROSS JOIN (
  SELECT 1 n UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
  UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8
) m;

-- 6) View (optional): latest log summary per module
CREATE OR REPLACE VIEW v_module_latest AS
SELECT
  m.ModuleKey,
  m.ScreenId,
  m.Id AS ModuleId,
  m.Status,
  (SELECT l.Date FROM Logs l WHERE l.ModuleKey = m.ModuleKey ORDER BY l.Date DESC LIMIT 1)   AS LastLogDate,
  (SELECT t.Name FROM Logs l LEFT JOIN Technicians t ON t.TechnicianId = l.TechnicianId
     WHERE l.ModuleKey = m.ModuleKey ORDER BY l.Date DESC LIMIT 1)                            AS LastTechnician,
  (SELECT n.Text FROM Logs l LEFT JOIN Notes n ON n.NoteId = l.NoteId
     WHERE l.ModuleKey = m.ModuleKey ORDER BY l.Date DESC LIMIT 1)                            AS LastNote;
