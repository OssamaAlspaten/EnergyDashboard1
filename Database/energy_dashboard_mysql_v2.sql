-- energy_dashboard_mysql_v2.sql
-- All-in-one schema + seed for MySQL/MariaDB
-- Run this file once via phpMyAdmin Import.

/* Session */
SET NAMES utf8mb4;
SET time_zone = '+00:00';

/* 1) Database */
CREATE DATABASE IF NOT EXISTS `energy_dashboard`
  /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;
USE `energy_dashboard`;

/* 2) Drop existing (safe) */
SET FOREIGN_KEY_CHECKS = 0;
DROP VIEW IF EXISTS `v_module_latest`;
DROP TABLE IF EXISTS `Logs`;
DROP TABLE IF EXISTS `Modules`;
DROP TABLE IF EXISTS `Technicians`;
DROP TABLE IF EXISTS `Notes`;
DROP TABLE IF EXISTS `Screens`;
SET FOREIGN_KEY_CHECKS = 1;

/* 3) Core tables */
CREATE TABLE `Screens` (
  `Id`        VARCHAR(50)  NOT NULL,
  `Name`      VARCHAR(255) NOT NULL,
  `Location`  VARCHAR(255) NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Technicians` (
  `TechnicianId` INT NOT NULL AUTO_INCREMENT,
  `Name`         VARCHAR(150) NOT NULL,
  `IsActive`     TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`TechnicianId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Notes` (
  `NoteId`   INT NOT NULL AUTO_INCREMENT,
  `Text`     VARCHAR(255) NOT NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`NoteId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* Modules: surrogate PK + unique(ScreenId, Id) */
CREATE TABLE `Modules` (
  `ModuleKey` INT NOT NULL AUTO_INCREMENT,
  `ScreenId`  VARCHAR(50) NOT NULL,
  `Id`        VARCHAR(50) NOT NULL,   -- e.g. R1-M1
  `Status`    VARCHAR(50) DEFAULT 'Unknown',
  PRIMARY KEY (`ModuleKey`),
  UNIQUE KEY `UX_Modules_ScreenId_Id` (`ScreenId`, `Id`),
  CONSTRAINT `FK_Mod_Screen`
    FOREIGN KEY (`ScreenId`) REFERENCES `Screens`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* Logs referencing ModuleKey + optional technician/note */
CREATE TABLE `Logs` (
  `LogId`        INT NOT NULL AUTO_INCREMENT,
  `ModuleKey`    INT NOT NULL,
  `Date`         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `TechnicianId` INT NULL,
  `NoteId`       INT NULL,
  `Solution`     TEXT NULL,
  PRIMARY KEY (`LogId`),
  KEY `IX_Logs_ModuleKey` (`ModuleKey`),
  KEY `IX_Logs_TechnicianId` (`TechnicianId`),
  KEY `IX_Logs_NoteId` (`NoteId`),
  CONSTRAINT `FK_Logs_Mod`  FOREIGN KEY (`ModuleKey`)    REFERENCES `Modules`(`ModuleKey`)       ON DELETE CASCADE,
  CONSTRAINT `FK_Logs_Tech` FOREIGN KEY (`TechnicianId`) REFERENCES `Technicians`(`TechnicianId`) ON DELETE SET NULL,
  CONSTRAINT `FK_Logs_Note` FOREIGN KEY (`NoteId`)       REFERENCES `Notes`(`NoteId`)             ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

/* 4) Seed data – Screens (full list) */
INSERT INTO `Screens` (`Id`, `Name`, `Location`) VALUES
('Energy001', 'عبدون - ED001 - عبدون نزول السفارة السورية', ''),
('Energy002', 'الدوار الخامس - ED002 - الدوار الخامس', ''),
('Energy003', 'الدوار الخامس - ED003 - فندق سانت ريجس', ''),
('Energy004', 'راس العين - ED004 - سيتي سنتر جبل عمان', ''),
('Energy005', 'الشميساني - ED005 - شارع الملكة نور مستشفى الأردن', ''),
('Energy006', 'شارع مكة - ED006 - دوار الكيلو', ''),
('Energy007', 'دوار الداخلية - ED007 - دوار الداخلية', ''),
('Energy008', 'وادي صقرة - ED008 - تقاطع وادي صقرا', ''),
('Energy009', 'عبدون - ED009 - عبدون حديقة بنك الإسكان', ''),
('Energy010', 'عبدون - ED010 - عبدون كويكساند جيم', ''),
('Energy011', 'الدوار السادس - ED011 - الدوار السادس', ''),
('Energy012', 'الدوار الثامن - ED012 - الدوار الثامن', ''),
('Energy013', 'بوليفارد العبدلي - ED013 - تقاطع العبدلي البوليفارد', ''),
('Energy014', 'عبدون - ED014 - بداية طريق المطار', ''),
('Energy015', 'خلدا - ED015 - خلدا شارع وصفي التل بجانب ماكدونالدز', ''),
('Energy016', 'الصويفية - ED016 - شارع المطار المدارس الأمريكية', ''),
('Energy017', 'الرابية - ED017 - تقاطع أم أذينة والرابية', ''),
('Energy018', 'شارع مكة - ED018 - شارع مكة المكرمة بل موندو كافيه', ''),
('Energy019', 'شارع مكة - ED019 - دوار الشعب', ''),
('Energy020', 'دابوق - ED020 - دوار دابوق', ''),
('Energy021', 'خلدا - ED021 - شارع وصفي التل بجانب مقهى استرولاب', ''),
('Energy022', 'عبدون - ED022 - كردور عبدون إشارة آل عون باتجاه مركز المدينة', ''),
('Energy023', 'الدوار الرابع - ED023 - الدوار الرابع', ''),
('Energy024', 'الدوار الثالث - ED024 - الدوار الثالث', ''),
('Energy025', 'دوار المدينة الرياضية - ED025 - دوار المدينة الرياضية', ''),
('Energy026', 'شارع المدينة - ED026 - شارع المدينة المنورة', ''),
('Energy027', 'الدوار السابع - ED027 - الدوار السابع', ''),
('Energy028', 'الروابي - ED028 - شارع المطار السابع مدخل السيفوي', ''),
('Energy029', 'تلاع العلي - ED029 - جسر الجامعة ضاحية الرشيد', ''),
('Energy030', 'الدوار الرابع - ED030 - مدخل الرئاسة', ''),
('Energy031', 'سيتي مول - ED031 - دوار المدينة الطبية', ''),
('Energy032', 'شارع الجامعة - ED032 - تقاطع مستشفى الجامعة', ''),
('Energy033', 'شارع عبدالله غوشة - ED033 - شارع عبدالله غوشة', ''),
('Energy034', 'الصويفية - ED034 - الصويفية المنطقة الصناعية', ''),
('Energy035', 'وادي صقرا - ED035 - تقاطع وادي صقرة باتجاه الدوار الخامس', ''),
('Energy036', 'المواصفات باتجه خلدا - ED036 - إشارة الموصافات والمقاييس باتجاه دوار دابوق', ''),
('Energy037', 'okba - ED037 - عبدون جسر عبدون باتجاه منطقة الفنادق', ''),
('Energy038', 'دير غبار باتجاه المطار - ED038 - إشارات دير غبار باتجاه شارع المطار', ''),
('Energy039', 'الرابية - ED039 - الرابية', ''),
('Energy040', 'الأسرة - ED040 - عبدون دوار مطعم الأسرة باتجاه عبدون', ''),
('Energy041', 'ال عون - ED041 - كردور عبدون إشارة آل عون باتجاه طريق المطار', ''),
('Energy042', 'الشميساني مركز هيا - ED042 - الشميساني مركز هيا باتجاه إشارات وادي صقرا', ''),
('Energy043', 'الشميساني مركز هيا - ED043 - الشميساني مركز هيا باتجاه دوار العبدلي', ''),
('Energy044', 'النهضة - ED044 - دوار النهضة باتجاه الدوار الثامن', ''),
('Energy045', 'النهضة - ED045 - دوار النهضة باتجاه وادي السير', ''),
('Energy046', 'دير غبار باتجاه السفارة - ED046 - إشارات دير غبار باتجاه السفارة الأمريكية', ''),
('Energy047', 'البشيتي باتجاه الواحة - ED047 - خلدا إشارات البشيتي باتجاه دوار الواحة', ''),
('Energy048', 'البشيتي باتجاه خلدا - ED048 - خلدا إشارات البشيتي باتجاه دوار دابوق', ''),
('Energy049', 'مواصفات - ED049 - إشارة الموصافات والمقاييس باتجاه صويلح', ''),
('Energy050', 'ساينت ريجس - ED050 - ساينت ريجس الدوار الخامس', '')
ON DUPLICATE KEY UPDATE
  `Name`=VALUES(`Name`), `Location`=VALUES(`Location`);


INSERT IGNORE INTO `Technicians` (`Name`) VALUES
('غير محدد'),('عبدالله'),('أحمد'),('محمد'),('رامي'),('ليث'),('حمزة');

INSERT IGNORE INTO `Notes` (`Text`) VALUES
('بدون ملاحظة'),('تبديل مزود طاقة'),('إعادة تشغيل'),
('تثبيت كابل/شبكة'),('تنظيف الوحدة'),('تحديث سوفتوير'),
('تم الحل - متابع');

/* 5) Generate 12×8 modules for every screen */
INSERT IGNORE INTO `Modules` (`ScreenId`, `Id`, `Status`)
SELECT s.`Id`,
       CONCAT('R', r.n, '-M', m.n),
       'Unknown'
FROM `Screens` s
CROSS JOIN (
  SELECT 1 n UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
  UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
) r
CROSS JOIN (
  SELECT 1 n UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
  UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8
) m;

/* 6) View: latest log info per module */
DROP VIEW IF EXISTS `v_module_latest`;
CREATE VIEW `v_module_latest` AS
SELECT
  m.`ModuleKey`,
  m.`ScreenId`,
  m.`Id`     AS `ModuleId`,
  m.`Status`,
  (SELECT l.`Date`
     FROM `Logs` l
     WHERE l.`ModuleKey` = m.`ModuleKey`
     ORDER BY l.`Date` DESC
     LIMIT 1) AS `LastLogDate`,
  (SELECT t.`Name`
     FROM `Logs` l
     LEFT JOIN `Technicians` t ON t.`TechnicianId` = l.`TechnicianId`
     WHERE l.`ModuleKey` = m.`ModuleKey`
     ORDER BY l.`Date` DESC
     LIMIT 1) AS `LastTechnician`,
  (SELECT n.`Text`
     FROM `Logs` l
     LEFT JOIN `Notes` n ON n.`NoteId` = l.`NoteId`
     WHERE l.`ModuleKey` = m.`ModuleKey`
     ORDER BY l.`Date` DESC
     LIMIT 1) AS `LastNote`
FROM `Modules` m;

/* 7) Quick checks
SELECT `ScreenId`, COUNT(*) AS `ModulesCount`
FROM `Modules` GROUP BY `ScreenId` ORDER BY `ScreenId`;
*/
