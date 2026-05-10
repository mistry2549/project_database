CREATE DATABASE  IF NOT EXISTS `event_management` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;
USE `event_management`;
-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: 127.0.0.1    Database: event_management
-- ------------------------------------------------------
-- Server version	10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `admins`
--

DROP TABLE IF EXISTS `admins`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `admins` (
  `admin_id` varchar(20) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL COMMENT 'เก็บเป็น BCrypt hash',
  `admin_name` varchar(100) NOT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`admin_id`),
  UNIQUE KEY `uq_admin_username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='ผู้ดูแลระบบ';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `admins`
--

LOCK TABLES `admins` WRITE;
/*!40000 ALTER TABLE `admins` DISABLE KEYS */;
INSERT INTO `admins` VALUES ('AD001','admin_root','$2a$12$0GN32ISSOWhnJMbL8MLFDuToI9wWdEZ9QkMHtahXXtcHCy5qAVK62','main_admin','2026-05-09 13:59:02'),('AD002','admin01','$2a$12$w0CW9NYf.ALGqlSWu7.7Ru8LI888OzVTSqxj9cXn3w4zXJCTcaA5K','HR','2026-05-10 14:36:06'),('AD003','admin02','$2a$12$Ce9w08WkDQ0nNt1Xy05KS.uYXFUkdoZ/cRanQArmwCkDa1zexcSzy','project_manager','2026-05-10 14:38:49');
/*!40000 ALTER TABLE `admins` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `clients`
--

DROP TABLE IF EXISTS `clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `clients` (
  `client_id` int(11) NOT NULL AUTO_INCREMENT,
  `company_name` varchar(255) NOT NULL,
  `contact_person` varchar(100) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `is_deleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0=active, 1=deleted',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`client_id`),
  UNIQUE KEY `uq_client_email` (`email`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='ลูกค้า/บริษัทที่ว่าจ้าง';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clients`
--

LOCK TABLES `clients` WRITE;
/*!40000 ALTER TABLE `clients` DISABLE KEYS */;
INSERT INTO `clients` VALUES (1,'บริษัท ทดสอบ จำกัด','สมชาย ใจดี','test@example.com','0951674850',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,'Hobby Company Co.,Ltd','hobby hobby','hobby@hobby.com','0875376495',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(3,'บริษัท นวัตกรรม จำกัด','วิภา รักงาน','innov@innov.com','0812345678',0,'2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `employees`
--

DROP TABLE IF EXISTS `employees`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `employees` (
  `employee_id` int(11) NOT NULL AUTO_INCREMENT,
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `department` varchar(100) DEFAULT NULL,
  `role` varchar(100) DEFAULT NULL,
  `is_deleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0=active, 1=deleted',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`employee_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='พนักงาน';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `employees`
--

LOCK TABLES `employees` WRITE;
/*!40000 ALTER TABLE `employees` DISABLE KEYS */;
INSERT INTO `employees` VALUES (1,'ธนารักษ์','ทองโสภา','Technical','Sound Engineer',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,'สมหญิง','รักดี','Creative','Art Director',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(3,'ประสิทธิ์','มั่นคง','Operations','Event Coordinator',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(4,'นภา','สวรรค์','Technical','Lighting Technician',0,'2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `employees` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `event_assignments`
--

DROP TABLE IF EXISTS `event_assignments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `event_assignments` (
  `assignment_id` int(11) NOT NULL AUTO_INCREMENT,
  `event_id` int(11) NOT NULL,
  `employee_id` int(11) NOT NULL,
  `task_role` varchar(100) DEFAULT NULL COMMENT 'บทบาทในงานนี้เช่น Sound Engineer',
  `assigned_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`assignment_id`),
  UNIQUE KEY `uq_assign_event_emp` (`event_id`,`employee_id`),
  KEY `idx_assign_employee` (`employee_id`),
  CONSTRAINT `fk_assign_employee` FOREIGN KEY (`employee_id`) REFERENCES `employees` (`employee_id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_assign_event` FOREIGN KEY (`event_id`) REFERENCES `events` (`event_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='พนักงานที่ถูก assign ลงงาน (events ↔ employees)';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `event_assignments`
--

LOCK TABLES `event_assignments` WRITE;
/*!40000 ALTER TABLE `event_assignments` DISABLE KEYS */;
INSERT INTO `event_assignments` VALUES (1,1,1,'Sound Engineer','2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,1,3,'Event Coordinator','2026-05-09 13:45:35','2026-05-09 13:45:35'),(3,2,2,'Art Director','2026-05-09 13:45:35','2026-05-09 13:45:35'),(4,2,4,'Lighting Technician','2026-05-09 13:45:35','2026-05-09 13:45:35'),(5,3,1,'Sound Engineer','2026-05-09 13:45:35','2026-05-09 13:45:35'),(6,3,3,'Event Coordinator','2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `event_assignments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `event_expenses`
--

DROP TABLE IF EXISTS `event_expenses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `event_expenses` (
  `expense_id` int(11) NOT NULL AUTO_INCREMENT,
  `event_id` int(11) NOT NULL,
  `vendor_id` int(11) DEFAULT NULL,
  `amount` decimal(12,2) NOT NULL COMMENT 'จำนวนเงินที่จ่าย (บาท)',
  `expense_details` text DEFAULT NULL,
  `expense_date` date DEFAULT NULL COMMENT 'วันที่จ่ายเงินจริง',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`expense_id`),
  KEY `idx_expense_event` (`event_id`),
  KEY `idx_expense_vendor` (`vendor_id`),
  CONSTRAINT `fk_expense_event` FOREIGN KEY (`event_id`) REFERENCES `events` (`event_id`) ON UPDATE CASCADE,
  CONSTRAINT `fk_expense_vendor` FOREIGN KEY (`vendor_id`) REFERENCES `vendors` (`vendor_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='ค่าใช้จ่ายของงาน — ใช้หักกับ budget';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `event_expenses`
--

LOCK TABLES `event_expenses` WRITE;
/*!40000 ALTER TABLE `event_expenses` DISABLE KEYS */;
INSERT INTO `event_expenses` VALUES (1,2,1,80000.00,'ค่าเช่าสถานที่ 2 วัน','2026-07-01','2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,2,2,45000.00,'อาหารและเครื่องดื่ม 100 คน','2026-07-10','2026-05-09 13:45:35','2026-05-09 13:45:35'),(3,3,3,120000.00,'ค่าเครื่องเสียงและแสง','2026-08-15','2026-05-09 13:45:35','2026-05-09 13:45:35'),(4,3,4,60000.00,'ค่าตกแต่งสถานที่','2026-08-15','2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `event_expenses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `events`
--

DROP TABLE IF EXISTS `events`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `events` (
  `event_id` int(11) NOT NULL AUTO_INCREMENT,
  `client_id` int(11) DEFAULT NULL,
  `event_name` varchar(255) NOT NULL,
  `event_type` varchar(100) DEFAULT NULL COMMENT 'เช่น Conference, Party, Seminar',
  `start_date` date DEFAULT NULL,
  `end_date` date DEFAULT NULL,
  `budget` decimal(12,2) DEFAULT NULL COMMENT 'งบประมาณตั้งต้น (บาท)',
  `status` enum('Pitching','Preparing','Ongoing','Completed','Cancelled') NOT NULL DEFAULT 'Pitching',
  `is_deleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0=active, 1=deleted',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`event_id`),
  KEY `idx_events_client` (`client_id`),
  KEY `idx_events_status` (`status`),
  KEY `idx_events_start_date` (`start_date`),
  CONSTRAINT `fk_events_client` FOREIGN KEY (`client_id`) REFERENCES `clients` (`client_id`) ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='งานอีเว้นท์ — ศูนย์กลางของระบบ';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `events`
--

LOCK TABLES `events` WRITE;
/*!40000 ALTER TABLE `events` DISABLE KEYS */;
INSERT INTO `events` VALUES (1,1,'สัมมนาบริษัทประจำปี 2568','Conference','2026-05-02','2026-05-03',5000000.00,'Pitching',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,2,'Hobby Annual Party','Party','2026-07-14','2026-07-15',170000.00,'Completed',0,'2026-05-09 13:45:35','2026-05-10 14:40:40'),(3,3,'นวัตกรรม Product Launch','Conference','2026-08-20','2026-08-20',800000.00,'Preparing',0,'2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `events` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary table structure for view `v_active_events`
--

DROP TABLE IF EXISTS `v_active_events`;
/*!50001 DROP VIEW IF EXISTS `v_active_events`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `v_active_events` AS SELECT
 1 AS `event_id`,
  1 AS `event_name`,
  1 AS `event_type`,
  1 AS `start_date`,
  1 AS `end_date`,
  1 AS `budget`,
  1 AS `status`,
  1 AS `created_at`,
  1 AS `updated_at`,
  1 AS `client_id`,
  1 AS `company_name`,
  1 AS `contact_person`,
  1 AS `client_phone` */;
SET character_set_client = @saved_cs_client;

--
-- Temporary table structure for view `v_employee_workload`
--

DROP TABLE IF EXISTS `v_employee_workload`;
/*!50001 DROP VIEW IF EXISTS `v_employee_workload`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `v_employee_workload` AS SELECT
 1 AS `employee_id`,
  1 AS `full_name`,
  1 AS `department`,
  1 AS `role`,
  1 AS `active_event_count`,
  1 AS `assigned_events` */;
SET character_set_client = @saved_cs_client;

--
-- Temporary table structure for view `v_event_budget_summary`
--

DROP TABLE IF EXISTS `v_event_budget_summary`;
/*!50001 DROP VIEW IF EXISTS `v_event_budget_summary`*/;
SET @saved_cs_client     = @@character_set_client;
SET character_set_client = utf8;
/*!50001 CREATE VIEW `v_event_budget_summary` AS SELECT
 1 AS `event_id`,
  1 AS `event_name`,
  1 AS `status`,
  1 AS `company_name`,
  1 AS `budget`,
  1 AS `total_spent`,
  1 AS `budget_remaining` */;
SET character_set_client = @saved_cs_client;

--
-- Table structure for table `vendors`
--

DROP TABLE IF EXISTS `vendors`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `vendors` (
  `vendor_id` int(11) NOT NULL AUTO_INCREMENT,
  `vendor_name` varchar(255) NOT NULL,
  `service_type` varchar(100) DEFAULT NULL COMMENT 'เช่น Location, Catering, AV',
  `contact_info` varchar(255) DEFAULT NULL,
  `is_deleted` tinyint(1) NOT NULL DEFAULT 0 COMMENT '0=active, 1=deleted',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp(),
  PRIMARY KEY (`vendor_id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='ซัพพลายเออร์';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vendors`
--

LOCK TABLES `vendors` WRITE;
/*!40000 ALTER TABLE `vendors` DISABLE KEYS */;
INSERT INTO `vendors` VALUES (1,'Sing Garden','Location','0984583887',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(2,'LEO Catering','Catering','0948374374',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(3,'SoundPro','AV','0923456789',0,'2026-05-09 13:45:35','2026-05-09 13:45:35'),(4,'Flash Decoration','Decoration','0934567890',0,'2026-05-09 13:45:35','2026-05-09 13:45:35');
/*!40000 ALTER TABLE `vendors` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Final view structure for view `v_active_events`
--

/*!50001 DROP VIEW IF EXISTS `v_active_events`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_active_events` AS select `e`.`event_id` AS `event_id`,`e`.`event_name` AS `event_name`,`e`.`event_type` AS `event_type`,`e`.`start_date` AS `start_date`,`e`.`end_date` AS `end_date`,`e`.`budget` AS `budget`,`e`.`status` AS `status`,`e`.`created_at` AS `created_at`,`e`.`updated_at` AS `updated_at`,`c`.`client_id` AS `client_id`,`c`.`company_name` AS `company_name`,`c`.`contact_person` AS `contact_person`,`c`.`phone` AS `client_phone` from (`events` `e` left join `clients` `c` on(`e`.`client_id` = `c`.`client_id` and `c`.`is_deleted` = 0)) where `e`.`is_deleted` = 0 */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `v_employee_workload`
--

/*!50001 DROP VIEW IF EXISTS `v_employee_workload`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_employee_workload` AS select `emp`.`employee_id` AS `employee_id`,concat(`emp`.`first_name`,' ',`emp`.`last_name`) AS `full_name`,`emp`.`department` AS `department`,`emp`.`role` AS `role`,count(`ea`.`assignment_id`) AS `active_event_count`,group_concat(`e`.`event_name` order by `e`.`start_date` ASC separator ', ') AS `assigned_events` from ((`employees` `emp` left join `event_assignments` `ea` on(`emp`.`employee_id` = `ea`.`employee_id`)) left join `events` `e` on(`ea`.`event_id` = `e`.`event_id` and `e`.`is_deleted` = 0 and `e`.`status` not in ('Completed','Cancelled'))) where `emp`.`is_deleted` = 0 group by `emp`.`employee_id`,`emp`.`first_name`,`emp`.`last_name`,`emp`.`department`,`emp`.`role` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `v_event_budget_summary`
--

/*!50001 DROP VIEW IF EXISTS `v_event_budget_summary`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_general_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `v_event_budget_summary` AS select `e`.`event_id` AS `event_id`,`e`.`event_name` AS `event_name`,`e`.`status` AS `status`,`c`.`company_name` AS `company_name`,`e`.`budget` AS `budget`,coalesce(sum(`ex`.`amount`),0) AS `total_spent`,`e`.`budget` - coalesce(sum(`ex`.`amount`),0) AS `budget_remaining` from ((`events` `e` left join `clients` `c` on(`e`.`client_id` = `c`.`client_id`)) left join `event_expenses` `ex` on(`e`.`event_id` = `ex`.`event_id`)) where `e`.`is_deleted` = 0 group by `e`.`event_id`,`e`.`event_name`,`e`.`status`,`c`.`company_name`,`e`.`budget` */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-05-10 15:33:46
