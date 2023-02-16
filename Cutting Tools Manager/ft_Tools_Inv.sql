CREATE DATABASE  IF NOT EXISTS `ft_tools_inv` /*!40100 DEFAULT CHARACTER SET utf8 */;
USE `ft_tools_inv`;
-- MySQL dump 10.13  Distrib 5.6.23, for Win64 (x86_64)
--
-- Host: localhost    Database: ft_tools_inv
-- ------------------------------------------------------
-- Server version	5.6.25-log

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
-- Table structure for table `dummy_tools_master`
--

DROP TABLE IF EXISTS `dummy_tools_master`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `dummy_tools_master` (
  `Category_Code` varchar(2) DEFAULT NULL COMMENT 'ASSIGNED BY DEVELOPER',
  `UID` int(6) NOT NULL,
  `AID` varchar(8) DEFAULT NULL,
  `UOM` varchar(1) DEFAULT NULL COMMENT 'Unit_MainTool_ID',
  `Tool_Type` varchar(40) DEFAULT NULL,
  `Mfg_Code` varchar(45) DEFAULT NULL,
  `Cutting_Dia` double DEFAULT NULL,
  `CorRad` varchar(15) DEFAULT NULL,
  `Shank_Dia` double DEFAULT NULL,
  `NoOf_Flutes` int(3) DEFAULT NULL,
  `Flute_Len` double DEFAULT NULL,
  `Neck_Type` int(1) DEFAULT NULL,
  `Neck_Len` double DEFAULT NULL,
  `Neck_Dia` double DEFAULT NULL,
  `Total_Length` int(4) DEFAULT NULL,
  `Helix_Angle_ThreadSpec` varchar(20) DEFAULT NULL,
  `Tool_Matl` varchar(15) DEFAULT NULL,
  `Make` varchar(15) DEFAULT NULL,
  `Matl_Geom` varchar(45) DEFAULT NULL,
  `Coating` varchar(15) DEFAULT NULL,
  `Operation_UOP` varchar(35) DEFAULT NULL,
  `ToolLife_Rg` int(4) DEFAULT NULL,
  `ToolLife_Fn` int(4) DEFAULT NULL,
  `Regrind_Possible` varchar(15) DEFAULT NULL,
  `Tool_Spec_Tolerance` varchar(20) DEFAULT NULL,
  `MOQ` int(4) DEFAULT NULL,
  `Min_Inventory` int(5) DEFAULT NULL,
  `Lead_Time` int(3) DEFAULT NULL,
  `Dwg_Ref` varchar(45) DEFAULT NULL,
  `Remarks` varchar(200) DEFAULT NULL,
  `Cutter_List` varchar(200) DEFAULT NULL,
  `Thread_Hole_Type` varchar(20) DEFAULT NULL,
  `Project_Code` varchar(45) DEFAULT NULL,
  `Created_time` datetime DEFAULT NULL,
  `Altered_Time` datetime DEFAULT NULL,
  `Creator_ID` int(5) DEFAULT NULL,
  `Duplicate` int(6) DEFAULT NULL,
  PRIMARY KEY (`UID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='CUTTING TOOLS RELATED MASTER DB TABLE - NOT IN USE AT PRESENT - DUMMY';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `dummy_tools_master`
--

LOCK TABLES `dummy_tools_master` WRITE;
/*!40000 ALTER TABLE `dummy_tools_master` DISABLE KEYS */;
INSERT INTO `dummy_tools_master` VALUES (NULL,110000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,120000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,130000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,140000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,150000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,160000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,170000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,180000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,190000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,200000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,210000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,220000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,230000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,240000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,250000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,260000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,270000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,280000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,290000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,300000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,310000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,320000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,330000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,340000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,350000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,360000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,370000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,380000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,390000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(NULL,400000,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL);
/*!40000 ALTER TABLE `dummy_tools_master` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `lic`
--

DROP TABLE IF EXISTS `lic`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `lic` (
  `eid` int(11) NOT NULL,
  `mac` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `lic`
--

LOCK TABLES `lic` WRITE;
/*!40000 ALTER TABLE `lic` DISABLE KEYS */;
/*!40000 ALTER TABLE `lic` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `list_tool_holder`
--

DROP TABLE IF EXISTS `list_tool_holder`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `list_tool_holder` (
  `UID` int(3) NOT NULL,
  `Units` varchar(1) DEFAULT NULL,
  `Mfg_Code` varchar(45) NOT NULL,
  `Make` varchar(45) NOT NULL,
  `Max_Dia` double DEFAULT NULL,
  `Min_Dia_Range` double DEFAULT NULL,
  `Nose_Dia` double DEFAULT NULL,
  `Gauge_Plane_Height` int(5) DEFAULT NULL,
  `Spindle_Taper` varchar(15) DEFAULT NULL,
  `Remarks` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`UID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `list_tool_holder`
--

LOCK TABLES `list_tool_holder` WRITE;
/*!40000 ALTER TABLE `list_tool_holder` DISABLE KEYS */;
/*!40000 ALTER TABLE `list_tool_holder` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `list_tools_alter`
--

DROP TABLE IF EXISTS `list_tools_alter`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `list_tools_alter` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `UID` int(6) NOT NULL,
  `Alterer_ID` int(1) NOT NULL COMMENT 'ALTERED PERSON LOGIN',
  `Alter_Notes` varchar(250) NOT NULL,
  `Alter_Time` datetime NOT NULL,
  `Alter_Count` int(1) NOT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='ALTERED DATA CAPTURE';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `list_tools_alter`
--

LOCK TABLES `list_tools_alter` WRITE;
/*!40000 ALTER TABLE `list_tools_alter` DISABLE KEYS */;
/*!40000 ALTER TABLE `list_tools_alter` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `list_tools_master`
--

DROP TABLE IF EXISTS `list_tools_master`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `list_tools_master` (
  `Category_Code` varchar(2) DEFAULT NULL COMMENT 'ASSIGNED BY DEVELOPER',
  `UID` int(6) NOT NULL,
  `AID` varchar(8) DEFAULT NULL,
  `UOM` varchar(1) DEFAULT NULL COMMENT 'Unit_MainTool_ID',
  `Tool_Type` varchar(40) DEFAULT NULL,
  `Mfg_Code` varchar(45) DEFAULT NULL,
  `Cutting_Dia` double DEFAULT NULL,
  `CorRad` varchar(15) DEFAULT NULL,
  `Shank_Dia` double DEFAULT NULL,
  `NoOf_Flutes` int(3) DEFAULT NULL,
  `Flute_Len` double DEFAULT NULL,
  `Neck_Type` int(1) DEFAULT NULL,
  `Neck_Len` double DEFAULT NULL,
  `Neck_Dia` double DEFAULT NULL,
  `Total_Length` int(4) DEFAULT NULL,
  `Helix_Angle_ThreadSpec` varchar(20) DEFAULT NULL,
  `Tool_Matl` varchar(15) DEFAULT NULL,
  `Make` varchar(15) DEFAULT NULL,
  `Matl_Geom` varchar(45) DEFAULT NULL,
  `Coating` varchar(15) DEFAULT NULL,
  `Operation_UOP` varchar(35) DEFAULT NULL,
  `ToolLife_Rg` int(4) DEFAULT NULL,
  `ToolLife_Fn` int(4) DEFAULT NULL,
  `Regrind_Possible` varchar(15) DEFAULT NULL,
  `Tool_Spec_Tolerance` varchar(20) DEFAULT NULL,
  `MOQ` int(4) DEFAULT NULL,
  `Min_Inventory` int(5) DEFAULT NULL,
  `Lead_Time` int(3) DEFAULT NULL,
  `Dwg_Ref` varchar(45) DEFAULT NULL,
  `Remarks` varchar(200) DEFAULT NULL,
  `Cutter_List` varchar(200) DEFAULT NULL,
  `Thread_Hole_Type` varchar(20) DEFAULT NULL,
  `Project_Code` varchar(45) DEFAULT NULL,
  `Created_time` datetime DEFAULT NULL,
  `Altered_Time` datetime DEFAULT NULL,
  `Creator_ID` int(5) DEFAULT NULL,
  `Duplicate` int(6) DEFAULT NULL,
  PRIMARY KEY (`UID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='CUTTING TOOL MASTER LIST';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `list_tools_master`
--

LOCK TABLES `list_tools_master` WRITE;
/*!40000 ALTER TABLE `list_tools_master` DISABLE KEYS */;
INSERT INTO `list_tools_master` VALUES ('S',110001,'EM-0001','M',NULL,'EMS10',10,'0',10,6,30,3,NULL,NULL,100,'45','Carbide','MILLSTAR',' Common','AlTiN','C',120,120,'N','NIL',1,1,1,'N/A','1','NIL','|',NULL,'2016-10-26 00:21:35',NULL,5,NULL),('S',110002,'EM-0002','M',NULL,'EMS12',12,'0',12,6,36,3,NULL,NULL,100,'45','Carbide','MILLSTAR',' Common','AlTiN','C',120,120,'N','NIL',1,1,1,'N/A','1','NIL','|',NULL,'2016-10-26 00:22:37',NULL,5,NULL),('S',110003,'EM-0003','M',NULL,'EMS-6-EX',6,'0',6,6,18,3,NULL,NULL,75,'45','Carbide','MILLSTAR',' Common','AlTiN','C',120,120,'N','NIL',1,1,1,'N/A','1','NIL','|',NULL,'2016-10-26 00:48:19',NULL,5,NULL),('S',120001,'BM-0001','M',NULL,'BM6',6,'3',6,2,6,3,NULL,NULL,75,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,2,'123','123','NIL','|',NULL,'2016-10-18 19:28:24',NULL,NULL,NULL),('S',120002,'BM-0002','M',NULL,'BM10',10,'5',10,2,10,3,NULL,NULL,100,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,21,'123','123','NIL','|',NULL,'2016-10-18 19:29:30',NULL,NULL,NULL),('S',120003,'BM-0003','M',NULL,'BM 12.0',12,'6',12,2,12,1,36,11.8,100,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 14:59:01',NULL,NULL,NULL),('S',120004,'BM-0004','M',NULL,'BM 8.0',8,'4',8,2,8,3,NULL,NULL,90,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 15:03:02',NULL,NULL,NULL),('S',140001,'DR-0001','M',NULL,'10 DRILL',10,'120',10,2,50,3,NULL,NULL,100,'30','Carbide','YG1','Common','TLN',NULL,NULL,120,'Y','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-18 20:44:54',NULL,NULL,NULL),('S',140002,'DR-0002','M',NULL,'DRILL 6',6,'120',6,2,36,3,NULL,NULL,100,'30','Carbide','YG1','Common','UNCOATED',NULL,NULL,120,'Y','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 15:13:23',NULL,NULL,350008),('S',170001,'HM-0001','M',NULL,'HOLEMILL 10',10,NULL,10,3,10,3,NULL,NULL,100,'30','Carbide','MILLSTAR','Common','TLN','R',120,NULL,'N','123',2,2,12,'123','123','NIL','|',NULL,'2016-10-18 11:49:16',NULL,NULL,NULL),('S',180001,'TM-0001','M',NULL,'TM M12',9,'METRIC',10,3,5,1,36,8,100,'M16','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','6H',1,1,12,'N/A','123','NIL','|',NULL,'2016-10-20 00:05:16',NULL,NULL,NULL),('S',250003,'FR-0003','M',NULL,'FORM 10',10,NULL,10,3,10,0,NULL,NULL,100,'30','Carbide','WOLF','Aluminium (All Grades)','UNCOATED','R',120,NULL,'N','123',2,2,21,'123','123','NIL','|',NULL,'2016-10-18 11:57:15',NULL,NULL,NULL),('S',250004,'FR-0004','M',NULL,'FORM 10',10,NULL,10,3,10,0,NULL,NULL,100,'30','Carbide','WOLF','Aluminium (All Grades)','UNCOATED','R',120,NULL,'N','123',2,2,21,'123','123','NIL','|',NULL,'2016-10-18 12:12:37',NULL,NULL,NULL),('S',260001,'BT-0001','M',NULL,'BUR 10',10,'0.5',10,3,10,3,NULL,NULL,100,'|','Steel','BRIGHT','Aluminium (All Grades)','UNCOATED',NULL,NULL,600,NULL,'NIL',2,2,21,'123','123','NIL','|',NULL,'2016-10-18 14:02:06',NULL,NULL,NULL),('I',270001,'IS-0001','M','Facemill Cutter','FM 50',50,NULL,22,3,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Aluminium (All Grades)','|','C',NULL,NULL,'Indexable','NIL',1,1,7,'N/A','123\r\n','NIL','|',NULL,'2016-10-19 22:53:20',NULL,NULL,NULL),('I',270002,'IS-0002','M','Back Taper Cutter','FMB 50',50,NULL,22,3,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Aluminium (All Grades)','|','C',NULL,NULL,'Indexable','NIL',1,1,7,'N/A','123','NIL','|',NULL,'2016-10-19 23:01:35',NULL,NULL,NULL),('I',270003,'IS-0003','M','Square Shoulder Cutter','SQ32',32,NULL,16,3,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Common','|','R',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-19 23:33:47',NULL,NULL,NULL),('I',270004,'IS-0004','M','Round Insert Cutter','RM 50',50,NULL,22,5,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-19 23:35:17',NULL,NULL,NULL),('I',270005,'IS-0005','M','High Feed Cutter','HF 50',50,NULL,22,5,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Common','|','R',NULL,NULL,'Indexable','NIL',1,1,15,'N/A','123','NIL','|',NULL,'2016-10-19 23:36:44',NULL,NULL,NULL),('I',270006,'IS-0006','M','Drilling Cutter','DRILL 60',60,NULL,26,2,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Common','|',NULL,NULL,NULL,'Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-19 23:38:29',NULL,NULL,NULL),('I',270007,'IS-0007','M','U-Drill Cutter','UDRILL 60',60,NULL,26,2,0,0,NULL,NULL,50,'|','Steel','MILLSTAR','Common','|',NULL,NULL,NULL,'Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-19 23:43:41',NULL,NULL,NULL),('I',280001,'IT-0001','M','Square Shoulder Type Shank','SQM 50',25,NULL,25,3,0,1,50,24.6,150,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,12,'N/A','12','NIL','|',NULL,'2016-10-19 23:45:50',NULL,NULL,NULL),('I',280002,'IT-0002','M','Back Taper Type Shank','BSS 25',25,NULL,25,3,0,1,50,24.6,150,'|','Steel','MILLSTAR','Common','|','R',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-19 23:46:53',NULL,NULL,NULL),('I',280003,'IT-0003','M','Back Taper Type Shank','BSS 25',25,NULL,25,3,0,1,50,24,150,'|','Steel','MILLSTAR','Common','|','R',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-19 23:47:02',NULL,NULL,NULL),('I',280004,'IT-0004','M','High Feed Insert Shank','HFSS 25',25,NULL,25,3,0,1,50,24.6,150,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-19 23:49:26',NULL,NULL,NULL),('I',280005,'IT-0005','M','Ballnose Insert Shank','SFCY 12',12,'6',12,1,0,1,36,11,125,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-19 23:51:05',NULL,NULL,NULL),('I',280006,'IT-0006','M','Corner Radius Endmill Shank','CYF 16',16,NULL,16,1,0,1,50,15.5,150,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-19 23:51:54',NULL,NULL,NULL),('I',280007,'IT-0007','M','Thread Mill Shank','TM 10',12,NULL,12,1,0,1,50,11,100,'|','Steel','MILLSTAR','Common','|','R',NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','12','NIL','|',NULL,'2016-10-19 23:53:40',NULL,NULL,NULL),('I',280008,'IT-0008','M','Thread Mill Shank','SHANK M12',10,NULL,10,1,0,3,NULL,NULL,100,'M12','Steel','MILLSTAR','Stainless Steel (400 Series)','|','C',NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','12','NIL','|',NULL,'2016-10-20 00:07:36',NULL,NULL,NULL),('I',280009,'IT-0009','M','Drilling Shank','DRILL 16',16,NULL,16,2,0,3,NULL,NULL,100,'|','Steel','MILLSTAR','Common','|',NULL,NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-20 00:08:21',NULL,NULL,NULL),('I',280010,'IT-0010','M','Drilling Shank','DRILL 16',16,NULL,16,2,0,1,50,15,100,'|','Steel','MILLSTAR','Common','|',NULL,NULL,NULL,'Non Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-20 00:08:41',NULL,NULL,NULL),('I',280011,'IT-0011','M','U-Drill Shank','UDRILL 16',16,NULL,16,2,0,3,NULL,NULL,100,'|','Steel','MILLSTAR','Common','|',NULL,NULL,NULL,'Indexable','NIL',1,1,1,'N/A','1','NIL','|',NULL,'2016-10-20 00:09:38',NULL,NULL,NULL),('I',280012,'IT-0012','M','T-Slot Shank','T-SLOT 25',25,NULL,25,3,0,3,NULL,NULL,150,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-20 00:15:14',NULL,NULL,NULL),('I',280013,'IT-0013','M','T-Slot Shank','T-SLOT - 25',25,NULL,25,3,0,3,NULL,NULL,150,'|','Steel','MILLSTAR','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-20 00:15:32',NULL,NULL,NULL),('I',280014,'IT-0014','M','ISO Milling Insert Shank','TRIAL',32,NULL,32,3,0,3,NULL,NULL,150,'|','Steel','UNKNOWN','Common','|','C',NULL,NULL,'Indexable','NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-20 00:18:18',NULL,NULL,NULL),('I',290001,'BH-0001','M','Integral BT - 40 Type','BORING HEAD BT40-150',150,'16',0,0,0,0,60,70,150,'0','Steel','UNKNOWN','Common','|','C',NULL,NULL,NULL,'NIL',1,1,30,'N/A','123','NIL','|',NULL,'2016-10-20 17:36:26',NULL,5,NULL),('I',290002,'BH-0002','M','Integral BBT - 40 Type','BORING BBT - 160',160,'16',0,0,0,0,50,70,150,'0','Steel','UNKNOWN','Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','121','NIL','|',NULL,'2016-10-20 17:55:49',NULL,5,NULL),('I',290003,'BH-0003','M','Cylindrical Type','CYL 160',160,'16',32,0,0,0,50,70,150,'0','Steel','UNKNOWN','Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-20 17:57:45',NULL,5,NULL),('I',310001,'BT-0001','M','Cylindrical Type','BORING TOOL 160',160,'150',32,2,0,3,NULL,NULL,150,'|','Steel','SYIC','Common','|','Rough Boring',NULL,NULL,NULL,'QWERTY',1,1,15,'123','123','NIL','|',NULL,'2016-10-21 01:11:59',NULL,5,NULL),('I',310002,'BT-0002','M','Integral BT - 40 Type','BORE INT - BT40 -160',160,'150',0,2,0,1,50,155,150,'|','Steel','SYIC','Common','|','Finish Boring',NULL,NULL,NULL,'QSF',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 01:14:45',NULL,5,NULL),('I',310003,'BT-0003','M','Integral BBT - 40 Type','BBT40 BORE',160,'150',0,2,0,3,NULL,NULL,150,'|','Steel','SYIC','Common','|','Rough Boring',NULL,NULL,NULL,'QWERTY',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 01:16:36',NULL,5,NULL),('I',320001,'TT-0001','M','External ISO Turning Tool','PCLNL 25-25',0,NULL,25,0,0,0,NULL,25,150,'|','Steel','YG1','Common','|','C',NULL,NULL,NULL,'PCLNL',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 10:05:03',NULL,5,NULL),('I',320002,'TT-0002','M','External ISO Turning Tool','PCLNL 25-32',0,NULL,25,0,0,0,NULL,25,150,'|','Steel','YG1','Common','|','C',NULL,NULL,NULL,'PCLNL',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 10:05:13',NULL,5,NULL),('I',320003,'TT-0003','M','External Grooving and Parting Tool','PCCTC-25',0,NULL,25,0,0,0,NULL,25,150,'|','Steel',' UNKNOWN',' Common','|','C',NULL,NULL,NULL,'123',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 10:42:16',NULL,5,NULL),('I',320004,'TT-0004','M','External Thread Turning Tool','TM TURNING 25',0,NULL,25,0,0,0,NULL,25,150,'GENERAL','Steel','SYIC',' Common','|','C',NULL,NULL,NULL,'123',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-21 10:58:25',NULL,5,NULL),('I',320005,'TT-0005','M','External Special Turning Tool','ESP 25',0,NULL,25,0,0,0,NULL,25,150,'|','Steel','SYIC',' Common','|','C',NULL,NULL,NULL,'123',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-21 11:01:08',NULL,5,NULL),('I',320006,'TT-0006','M','Internal ISO Turning Tool','INTER 25',0,NULL,25,0,0,0,NULL,NULL,150,'|','Steel','NAYANA',' Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-21 11:01:53',NULL,5,NULL),('I',320007,'TT-0007','M','Internal Grooving and Parting Tool','INT GR 25',0,NULL,25,0,0,0,NULL,NULL,150,'|','Steel','MILLSTAR',' Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','1','NIL','|',NULL,'2016-10-21 11:05:29',NULL,5,NULL),('I',320008,'TT-0008','M','Internal Thread Turning Tool','INT THREAD',0,NULL,25,0,0,0,NULL,NULL,150,'M12 - M16','Steel','SYIC',' Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-21 13:39:59',NULL,5,NULL),('I',320009,'TT-0009','M','Internal Thread Turning Tool','THREAD INT',0,NULL,25,0,0,0,NULL,NULL,150,'M12','Steel','SPIRAL',' Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-21 14:13:38',NULL,5,NULL),('I',320010,'TT-0010','M','Internal Special Turning Tool','SPEIAL INT',0,NULL,25,0,0,0,NULL,NULL,150,'|','Steel','SPIRAL',' Common','|','C',NULL,NULL,NULL,'NIL',1,1,1,'N/A','123','NIL','|',NULL,'2016-10-21 14:14:35',NULL,5,NULL),('I',330001,'II-0001','M','Square Shoulder Insert','VCGT 160412',4,'1.2',0,2,7,0,NULL,NULL,0,'0','Carbide','MILLSTAR','Aluminium (All Grades)','UNCOATED','C',600,1800,NULL,'NIL',10,10,15,'N/A','NIL','FMB 50\r\nSQM 50\r\n','|',NULL,'2016-10-21 22:21:10',NULL,6,NULL),('I',330002,'II-0002','M','Round Insert','FMI 12T3 - TLN',3,'6',0,4,3,0,NULL,NULL,0,'0','Carbide','MILLSTAR',' Common','TLN','R',480,NULL,NULL,'NIL',10,10,7,'N/A','NIL','RM 50\r\n','|',NULL,'2016-10-22 09:26:16',NULL,5,NULL),('I',330003,'II-0003','M','Drill Insert','DRILL 12',3,'120',0,2,5,0,NULL,NULL,0,'0','Carbide','MILLSTAR','Aluminium (All Grades)','UNCOATED',NULL,NULL,1200,NULL,'NIL',10,10,10,'N/A','NIL','DRILL 60\r\nUDRILL 16\r\n','|',NULL,'2016-10-23 00:23:55',NULL,5,NULL),('I',340001,'NI-0001','M','Ballnose Insert','RB 12 N FS-TLN',12,'6',0,2,6,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN','C',120,600,NULL,'NIL',10,10,7,'N/A','NIL','SFCY 12\r\n','|',NULL,'2016-10-23 00:13:20',NULL,5,NULL),('I',340002,'NI-0002','M','Corner Radius Endmill Insert','BD 16 N1.0 -TLN',16,'1.3',0,2,1.3,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN','C',60,120,NULL,'NIL',10,10,7,'N/A','NIL','CYF 16\r\n','|',NULL,'2016-10-23 00:22:07',NULL,5,NULL),('I',340003,'NI-0003','M','High Feed Insert','HF 16 -TLN',16,'1.7',0,2,1,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN','C',120,1200,NULL,'NIL',10,10,7,'N/A','123','CYF 16\r\n','|',NULL,'2016-10-23 00:25:13',NULL,5,NULL),('I',340004,'NI-0004','M','Drill Insert','DRILL 16 INSERT',16,'120',0,2,10,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN',NULL,NULL,600,NULL,'NIL',10,10,10,'N/A','NIL','DRILL 16\r\n','|',NULL,'2016-10-23 00:30:50',NULL,5,NULL),('I',340005,'NI-0005','M','Toroid Insert','TO 16',16,'4',0,2,4,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN','C',120,600,NULL,'NIL',10,10,10,'N/A','123','CYF 16\r\n','|',NULL,'2016-10-23 00:31:45',NULL,5,NULL),('I',340006,'NI-0006','M','Step Drill Insert','16/12 DRILL INSERT',16,'120',0,2,10,0,NULL,NULL,0,'|','Carbide','MILLSTAR',' Common','AlTiN',NULL,NULL,120,NULL,'NIL',10,10,10,'STEP DRILL 16','NIL','DRILL 16\r\n','|',NULL,'2016-10-23 00:34:28',NULL,5,NULL),('S',350001,'AT-0001','M','Drill','DRILL 6.4',6.4,'120',6.4,2,36,3,NULL,NULL,100,'30','Carbide','YG1','Aluminium (All Grades)','UNCOATED',NULL,NULL,120,'Y','NIL',1,1,7,'123','123','NIL','|',NULL,'2016-10-18 14:14:00',NULL,NULL,NULL),('S',350002,'AT-0002','M','Ballnose Endmill','BM6',6,'3',6,2,6,3,NULL,NULL,75,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,7,'123','123','NIL','|',NULL,'2016-10-18 14:28:57',NULL,NULL,NULL),('S',350003,'AT-0003','M','Ballnose Endmill','BM10',10,'5',10,2,10,3,NULL,NULL,100,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'N','NIL',1,1,21,'123','123','NIL','|',NULL,'2016-10-18 20:39:54',NULL,NULL,NULL),('S',350004,'AT-0004','M','Drill','10 DRILL',10,'120',10,2,50,3,NULL,NULL,100,'30','Carbide','YG1','Common','TLN',NULL,NULL,120,'N','NIL',1,1,15,'123','123','NIL','|',NULL,'2016-10-18 20:42:19',NULL,NULL,NULL),('S',350005,'AT-0005','M','Drill','DRILL 12',12,'120',12,2,36,3,NULL,NULL,100,'30','Carbide','YG1','Common','TLN',NULL,NULL,120,'N','NIL',1,1,7,'123','123','NIL','|',NULL,'2016-10-18 21:06:49',NULL,NULL,NULL),('S',350006,'AT-0006','M','Ballnose Endmill','BM 12.0',12,'6',12,2,12,1,36,11.8,100,'30','Carbide','MILLSTAR','Common','TLN','C',120,120,'Y','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 00:01:28',NULL,NULL,120003),('S',350007,'AT-0007','M','Ballnose Endmill','BM 8.0',8,'4',8,2,8,3,NULL,NULL,90,'30','Carbide','MILLSTAR','Common','TLN','R',120,NULL,'N','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 15:06:02',NULL,NULL,120004),('S',350008,'AT-0008','M','Drill','DRILL 6',6,'120',6,2,36,3,NULL,NULL,100,'30','Carbide','YG1','Common','UNCOATED',NULL,NULL,120,'Y','NIL',1,1,1,'123','123','NIL','|',NULL,'2016-10-19 15:16:16',NULL,NULL,140002),('IS',360001,'SS-0001','M',NULL,'MS10-6',0,NULL,0,0,0,0,NULL,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','NIL','FM 50\r\nFMB 50\r\n','|',NULL,'2016-10-20 20:48:42',NULL,5,NULL),('IS',360002,'SS-0002','M',NULL,'M2.5 SCREW',0,NULL,0,0,0,0,NULL,NULL,0,'|','|','UNKNOWN','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','123','BORING HEAD BT40-150\r\nBORING BBT - 160\r\n','|',NULL,'2016-10-20 20:55:00',NULL,5,NULL),('IS',360003,'SS-0003','M',NULL,'MS12-6',0,NULL,0,0,0,0,NULL,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','PACK OF 6','SFCY 12\r\nCYF 16\r\nDRILL 16\r\n','|',NULL,'2016-10-20 21:03:31',NULL,5,NULL),('IS',360004,'SS-0004','M',NULL,'MS-16-6',0,NULL,0,0,0,0,NULL,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',6,6,10,'N/A','NIL','CYF 16\r\n','|',NULL,'2016-10-23 00:37:39',NULL,5,NULL),('IS',370001,'SK-0001','M',NULL,'TX-T15',0,NULL,0,0,0,0,12,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','22','MS12-6\r\n','|',NULL,'2016-10-26 00:15:35',NULL,5,NULL),('IS',370002,'SK-0002','M',NULL,'TX-T20',0,NULL,0,0,0,0,12,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','12','MS10-6\r\n','|',NULL,'2016-10-26 00:16:35',NULL,5,NULL),('IS',370003,'SK-0003','M',NULL,'T20 TORQUE WRENCH',0,NULL,0,0,0,0,50,NULL,0,'|','|','MILLSTAR','|','|',NULL,NULL,NULL,NULL,'NIL',1,1,1,'N/A','1','MS10-6\r\n','|',NULL,'2016-10-26 00:35:22',NULL,5,NULL);
/*!40000 ALTER TABLE `list_tools_master` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `logic_result_table`
--

DROP TABLE IF EXISTS `logic_result_table`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `logic_result_table` (
  `data_exist` int(1) DEFAULT NULL,
  `uid` char(30) DEFAULT NULL,
  `created_date` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='USED ONLY FOR CROSS CHECKING THE NEW TOOL CREATION IN THE MASTER';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `logic_result_table`
--

LOCK TABLES `logic_result_table` WRITE;
/*!40000 ALTER TABLE `logic_result_table` DISABLE KEYS */;
/*!40000 ALTER TABLE `logic_result_table` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `new_table`
--

DROP TABLE IF EXISTS `new_table`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `new_table` (
  `SNo` int(11) NOT NULL,
  PRIMARY KEY (`SNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `new_table`
--

LOCK TABLES `new_table` WRITE;
/*!40000 ALTER TABLE `new_table` DISABLE KEYS */;
/*!40000 ALTER TABLE `new_table` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `new_table_1`
--

DROP TABLE IF EXISTS `new_table_1`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `new_table_1` (
  `idnew_table` int(11) NOT NULL,
  `new_tablecol` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`idnew_table`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `new_table_1`
--

LOCK TABLES `new_table_1` WRITE;
/*!40000 ALTER TABLE `new_table_1` DISABLE KEYS */;
/*!40000 ALTER TABLE `new_table_1` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_angle_head_tools`
--

DROP TABLE IF EXISTS `settings_angle_head_tools`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_angle_head_tools` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Tool_Type` varchar(40) DEFAULT NULL,
  `Type_SNo` int(2) DEFAULT NULL COMMENT 'FOR USAGE IN CREATING UID',
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8 COMMENT='ANGLE HEAD TOOLS MASTER';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_angle_head_tools`
--

LOCK TABLES `settings_angle_head_tools` WRITE;
/*!40000 ALTER TABLE `settings_angle_head_tools` DISABLE KEYS */;
INSERT INTO `settings_angle_head_tools` VALUES (1,'Drill',14),(2,'Step Drill',15),(3,'Reamer',16),(4,'Ballnose Endmill',12),(5,'Corner Radius Endmill',13),(6,'Flat Endmill',11),(7,'Holemill',17);
/*!40000 ALTER TABLE `settings_angle_head_tools` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_boring_operation_type`
--

DROP TABLE IF EXISTS `settings_boring_operation_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_boring_operation_type` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_boring_operation_type`
--

LOCK TABLES `settings_boring_operation_type` WRITE;
/*!40000 ALTER TABLE `settings_boring_operation_type` DISABLE KEYS */;
INSERT INTO `settings_boring_operation_type` VALUES (1,'Rough Boring'),(2,'Finish Boring'),(3,'Rough + Finish Boring'),(4,'Rough + Finish Boring + Chamfer'),(5,'Back Boring'),(6,'Special Boring');
/*!40000 ALTER TABLE `settings_boring_operation_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_insert_indexable`
--

DROP TABLE IF EXISTS `settings_insert_indexable`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_insert_indexable` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(30) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_insert_indexable`
--

LOCK TABLES `settings_insert_indexable` WRITE;
/*!40000 ALTER TABLE `settings_insert_indexable` DISABLE KEYS */;
INSERT INTO `settings_insert_indexable` VALUES (1,'Facemill Insert'),(2,'Square Shoulder Insert'),(3,'High Feed Insert'),(4,'Round Insert'),(5,'Corner Radius Type Insert'),(6,'Boring Insert'),(7,'Thread Mill Insert'),(8,'Drill Insert'),(9,'U-Drill Insert'),(10,'Reamer Insert'),(11,'ISO Milling'),(12,'ISO Turning'),(13,'Turning - Threading'),(14,'Turning - Grooving'),(15,'Turning - Parting'),(16,'Special Insert'),(17,'T-Slot Insert');
/*!40000 ALTER TABLE `settings_insert_indexable` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_insert_non_indexable`
--

DROP TABLE IF EXISTS `settings_insert_non_indexable`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_insert_non_indexable` (
  `eid` int(5) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_insert_non_indexable`
--

LOCK TABLES `settings_insert_non_indexable` WRITE;
/*!40000 ALTER TABLE `settings_insert_non_indexable` DISABLE KEYS */;
INSERT INTO `settings_insert_non_indexable` VALUES (1,'Ballnose Insert'),(2,'Corner Radius Endmill Insert'),(3,'High Feed Insert'),(4,'Back Draft Insert'),(5,'Back Draft + Straight Land Insert (BDS)'),(6,'Toroid Insert'),(7,'Drill Insert'),(8,'Step Drill Insert'),(9,'Reamer Insert'),(10,'Boring Insert');
/*!40000 ALTER TABLE `settings_insert_non_indexable` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_insert_tool_shank_material`
--

DROP TABLE IF EXISTS `settings_insert_tool_shank_material`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_insert_tool_shank_material` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Material` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_insert_tool_shank_material`
--

LOCK TABLES `settings_insert_tool_shank_material` WRITE;
/*!40000 ALTER TABLE `settings_insert_tool_shank_material` DISABLE KEYS */;
INSERT INTO `settings_insert_tool_shank_material` VALUES (1,'Steel'),(2,'Carbide'),(3,'Aluminium'),(4,'Anti Vibration Type');
/*!40000 ALTER TABLE `settings_insert_tool_shank_material` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_insert_tool_shank_type`
--

DROP TABLE IF EXISTS `settings_insert_tool_shank_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_insert_tool_shank_type` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_insert_tool_shank_type`
--

LOCK TABLES `settings_insert_tool_shank_type` WRITE;
/*!40000 ALTER TABLE `settings_insert_tool_shank_type` DISABLE KEYS */;
INSERT INTO `settings_insert_tool_shank_type` VALUES (1,'Square Shoulder Type Shank'),(2,'Back Taper Type Shank'),(3,'High Feed Insert Shank'),(4,'Round Insert Shank'),(5,'Ballnose Insert Shank'),(6,'Corner Radius Endmill Shank'),(7,'Thread Mill Shank'),(8,'Drilling Shank'),(9,'U-Drill Shank'),(10,'T-Slot Shank'),(11,'ISO Milling Insert Shank'),(12,'Reamer Shank'),(13,'Special Insert Shank');
/*!40000 ALTER TABLE `settings_insert_tool_shank_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_integral_shank_type`
--

DROP TABLE IF EXISTS `settings_integral_shank_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_integral_shank_type` (
  `id` int(5) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_integral_shank_type`
--

LOCK TABLES `settings_integral_shank_type` WRITE;
/*!40000 ALTER TABLE `settings_integral_shank_type` DISABLE KEYS */;
INSERT INTO `settings_integral_shank_type` VALUES (1,'Cylindrical Type','Y'),(2,'Integral BT - 40 Type','Y'),(3,'Integral BBT - 40 Type','Y'),(4,'Integral BT - 50 Type','N'),(5,'Integral BBT - 50 Type','N'),(6,'Integral HSK - 50A Type','N'),(7,'Integral HSK - 63A Type','N'),(8,'Integral HSK - 100A Type','N'),(9,'Integral CAT - 40 Type','N'),(10,'Integral CAT - 50 Type','N'),(11,'Integral SK - 40 Type','N'),(12,'Integral SK - 50 Type','N');
/*!40000 ALTER TABLE `settings_integral_shank_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_tax_type`
--

DROP TABLE IF EXISTS `settings_inv_tax_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_tax_type` (
  `ied` int(2) NOT NULL AUTO_INCREMENT,
  `Type` varchar(30) DEFAULT NULL,
  `%` double DEFAULT NULL,
  PRIMARY KEY (`ied`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8 COMMENT='USED FOR CALCULATING TAXATION WHILE ENTERING INTO INVENTORY';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_tax_type`
--

LOCK TABLES `settings_inv_tax_type` WRITE;
/*!40000 ALTER TABLE `settings_inv_tax_type` DISABLE KEYS */;
INSERT INTO `settings_inv_tax_type` VALUES (1,'KVAT @ 5.5%',5.5),(2,'KVAT @ 14.5%',14.5),(3,'CST @ 2%',2),(4,'CST @ 5.5 %',5.5),(5,'CST @ 14.5%',14.5),(6,'KVAT 5.5% + CENVAT 12%',19.215),(7,'KVAT 14.5% + CENVAT 12%',29.385),(8,'GST @ 18%',18);
/*!40000 ALTER TABLE `settings_inv_tax_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_tool_condition`
--

DROP TABLE IF EXISTS `settings_inv_tool_condition`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_tool_condition` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Condition` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8 COMMENT='TO BE USED ONLY WHEN CREATING A FRESH DATA BASE OF TOOLS AFTER WHICH ISSUE CONDITION WILL DETERMINE THE TOOL CONDITION STATUS';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_tool_condition`
--

LOCK TABLES `settings_inv_tool_condition` WRITE;
/*!40000 ALTER TABLE `settings_inv_tool_condition` DISABLE KEYS */;
INSERT INTO `settings_inv_tool_condition` VALUES (1,'New'),(2,'Used');
/*!40000 ALTER TABLE `settings_inv_tool_condition` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_tool_curr_location`
--

DROP TABLE IF EXISTS `settings_inv_tool_curr_location`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_tool_curr_location` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Location` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8 COMMENT='FOR USE TO IDENTIFY AND DESIGNATE A LOCATION FOR SPECIFIC TOOL STORAGE AFTER ENTRY INTO INVENTORY';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_tool_curr_location`
--

LOCK TABLES `settings_inv_tool_curr_location` WRITE;
/*!40000 ALTER TABLE `settings_inv_tool_curr_location` DISABLE KEYS */;
INSERT INTO `settings_inv_tool_curr_location` VALUES (1,'Tool Crib'),(2,'Mc Shop'),(3,'Regrinding'),(4,'Scrapped');
/*!40000 ALTER TABLE `settings_inv_tool_curr_location` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_tool_issued_to`
--

DROP TABLE IF EXISTS `settings_inv_tool_issued_to`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_tool_issued_to` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `To` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8 COMMENT='LOCATION OF TOOL ISSUE';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_tool_issued_to`
--

LOCK TABLES `settings_inv_tool_issued_to` WRITE;
/*!40000 ALTER TABLE `settings_inv_tool_issued_to` DISABLE KEYS */;
INSERT INTO `settings_inv_tool_issued_to` VALUES (1,'VMC_01'),(2,'VMC_02'),(3,'VMC_03'),(4,'VMC_04'),(5,'VMC_05');
/*!40000 ALTER TABLE `settings_inv_tool_issued_to` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_tool_return_condition`
--

DROP TABLE IF EXISTS `settings_inv_tool_return_condition`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_tool_return_condition` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Condition` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_tool_return_condition`
--

LOCK TABLES `settings_inv_tool_return_condition` WRITE;
/*!40000 ALTER TABLE `settings_inv_tool_return_condition` DISABLE KEYS */;
INSERT INTO `settings_inv_tool_return_condition` VALUES (1,'Good'),(2,'Regrind'),(3,'Scrap');
/*!40000 ALTER TABLE `settings_inv_tool_return_condition` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inv_vendor_list`
--

DROP TABLE IF EXISTS `settings_inv_vendor_list`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inv_vendor_list` (
  `eid` int(3) NOT NULL,
  `Vendor` varchar(50) DEFAULT NULL,
  `Code` varchar(5) DEFAULT NULL,
  `Location` varchar(20) DEFAULT NULL,
  `Brands` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inv_vendor_list`
--

LOCK TABLES `settings_inv_vendor_list` WRITE;
/*!40000 ALTER TABLE `settings_inv_vendor_list` DISABLE KEYS */;
INSERT INTO `settings_inv_vendor_list` VALUES (1,'HSM Consultants India Pvt. Ltd.',NULL,'In State','Millstar'),(2,'Conmak Sales',NULL,'In State','YG1');
/*!40000 ALTER TABLE `settings_inv_vendor_list` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_inventory`
--

DROP TABLE IF EXISTS `settings_inventory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_inventory` (
  `Sno` int(11) NOT NULL,
  `Item_Current_Location` varchar(15) DEFAULT NULL,
  `2` varchar(1) DEFAULT NULL,
  `Item_Issued_To` varchar(20) DEFAULT NULL,
  `4` varchar(1) DEFAULT NULL,
  `Tool_Return_Condition` varchar(15) DEFAULT NULL,
  `6` varchar(1) DEFAULT NULL,
  `Stock_Item_Condition` varchar(10) DEFAULT NULL,
  `8` varchar(1) DEFAULT NULL,
  `Tax_Type` varchar(40) DEFAULT NULL,
  `%` decimal(65,4) DEFAULT NULL,
  PRIMARY KEY (`Sno`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_inventory`
--

LOCK TABLES `settings_inventory` WRITE;
/*!40000 ALTER TABLE `settings_inventory` DISABLE KEYS */;
INSERT INTO `settings_inventory` VALUES (1,'Tool Crib',NULL,'VMC_01',NULL,'Good',NULL,'New',NULL,'KVAT @ 5.5%',0.0550),(2,'Mc Shop',NULL,'VMC_02',NULL,'Regrind',NULL,'Used',NULL,'KVAT @ 14.5%',0.1450),(3,'Regrinding',NULL,'VMC_03',NULL,'Scrap',NULL,NULL,NULL,'CST @ 2%',0.0200),(4,'Scrapped',NULL,'VMC_04',NULL,NULL,NULL,NULL,NULL,'CST @ 5.5 %',0.0550),(5,NULL,NULL,'VMC_05',NULL,NULL,NULL,NULL,NULL,'CST @ 14.5%',0.1450),(6,NULL,NULL,'SHOP',NULL,NULL,NULL,NULL,NULL,'CENVAT 12% + KVAT 5.5%',0.1816),(7,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'CENVAT 12% + KVAT 14.5%',0.2824),(8,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'GST @ 18%',0.1800);
/*!40000 ALTER TABLE `settings_inventory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_item_category`
--

DROP TABLE IF EXISTS `settings_item_category`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_item_category` (
  `eid` int(4) NOT NULL AUTO_INCREMENT,
  `Category` varchar(40) DEFAULT NULL,
  `Category_Code` varchar(3) DEFAULT NULL,
  `Permission` varchar(2) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_item_category`
--

LOCK TABLES `settings_item_category` WRITE;
/*!40000 ALTER TABLE `settings_item_category` DISABLE KEYS */;
INSERT INTO `settings_item_category` VALUES (1,'Solid Cutting Tool','S','Y'),(2,'Insert Type Cutting Tool','I','Y'),(3,'Spare for Insert Type Tool','IS','Y'),(4,'Tool Holder','HL','Y'),(5,'Extension for Tool Holder','HE','N'),(6,'Collet for Tool Holder','HC','Y'),(7,'Nut for Tool Holder','HN','Y'),(8,'Spares for Tool Holders','HS','Y');
/*!40000 ALTER TABLE `settings_item_category` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_login`
--

DROP TABLE IF EXISTS `settings_login`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_login` (
  `EID` int(4) NOT NULL,
  `Account` varchar(40) NOT NULL,
  `PW` varchar(15) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  `Role` int(1) DEFAULT NULL,
  PRIMARY KEY (`EID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='Login Credentials for Cutting Tool Master';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_login`
--

LOCK TABLES `settings_login` WRITE;
/*!40000 ALTER TABLE `settings_login` DISABLE KEYS */;
INSERT INTO `settings_login` VALUES (1,'SU','1','N',1),(2,'ADMIN','2','Y',2),(3,'SUPERVISOR','3','Y',3),(4,'STORES','4','Y',4),(5,'ENGINEERING','5','Y',5),(6,'PURCHASE','6','Y',6),(501,'Madhava Somayaji','1','Y',1);
/*!40000 ALTER TABLE `settings_login` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_make`
--

DROP TABLE IF EXISTS `settings_make`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_make` (
  `eid` int(11) NOT NULL,
  `Make` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_make`
--

LOCK TABLES `settings_make` WRITE;
/*!40000 ALTER TABLE `settings_make` DISABLE KEYS */;
INSERT INTO `settings_make` VALUES (0,' UNKNOWN'),(1,'MILLSTAR'),(2,'YG1'),(3,'WOLF'),(4,'SST'),(5,'TGT'),(6,'NAYANA'),(7,'NANOMILL'),(8,'SPIRAL'),(9,'BRIGHT'),(10,'SYIC');
/*!40000 ALTER TABLE `settings_make` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_material_geometry`
--

DROP TABLE IF EXISTS `settings_material_geometry`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_material_geometry` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Matl_Geom` varchar(40) DEFAULT NULL COMMENT 'MATERIAL WHICH CAN BE CUT USING THE TOOL CREATED',
  `Life_Factor` float DEFAULT NULL COMMENT 'FACTOR TO BE USED FOR CALCULATING TOOL LIFE WHEN THE TOOL IS USED ON MATERIALS OTHER THAN DESIGNATED ONE WHILE CREATING THE TOOL',
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8 COMMENT='MATERIAL TABLE FOR JOB MATERIAL';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_material_geometry`
--

LOCK TABLES `settings_material_geometry` WRITE;
/*!40000 ALTER TABLE `settings_material_geometry` DISABLE KEYS */;
INSERT INTO `settings_material_geometry` VALUES (1,'Aluminium (All Grades)',1),(2,'P20 / H13 (Less than 44 HRC)',0.4),(3,'H11 / H13 (44 to 55 HRC)',0.35),(4,'H11 / H13 (56 to 60 HRC)',0.3),(5,'Stainless Steel (400 Series)',0.5),(6,'Stainless Steel (300 Series / PH Steels)',0.3),(7,'Ti6Al4V (Bar Stock)',0.35),(8,'Ti6Al4V (Forged)',0.25),(9,'Inconel / Cobalt Chrome',0.15),(10,'Plastic',1.5),(11,' Common',1);
/*!40000 ALTER TABLE `settings_material_geometry` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_mc_operation_type`
--

DROP TABLE IF EXISTS `settings_mc_operation_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_mc_operation_type` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_mc_operation_type`
--

LOCK TABLES `settings_mc_operation_type` WRITE;
/*!40000 ALTER TABLE `settings_mc_operation_type` DISABLE KEYS */;
INSERT INTO `settings_mc_operation_type` VALUES (1,'Roughing'),(2,'Finishing'),(3,'Common');
/*!40000 ALTER TABLE `settings_mc_operation_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_misc`
--

DROP TABLE IF EXISTS `settings_misc`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_misc` (
  `SNo` int(1) NOT NULL,
  `Boring_Operation_Type` varchar(50) DEFAULT NULL,
  `2` varchar(1) DEFAULT NULL,
  `Make` varchar(20) DEFAULT NULL,
  `4` varchar(1) DEFAULT NULL,
  `Operation_Type` varchar(15) DEFAULT NULL,
  `6` varchar(1) DEFAULT NULL,
  `Packing_Unit` varchar(5) DEFAULT NULL,
  `8` varchar(1) DEFAULT NULL,
  `Regrind_Status` varchar(25) DEFAULT NULL,
  `10` varchar(1) DEFAULT NULL,
  `Spindle_Taper` varchar(15) DEFAULT NULL,
  `Spindle_Taper_Permission` varchar(1) DEFAULT NULL,
  `13` varchar(1) DEFAULT NULL,
  `Tool_Holder_Taper_Type` varchar(15) DEFAULT NULL,
  `Tool_Holder_Taper_Permission` varchar(1) DEFAULT NULL,
  `16` varchar(1) DEFAULT NULL,
  `Units` varchar(15) DEFAULT NULL,
  `18` varchar(1) DEFAULT NULL,
  `UOM` varchar(10) DEFAULT NULL,
  `20` varchar(1) DEFAULT NULL,
  `Choice` varchar(3) DEFAULT NULL,
  `22` varchar(1) DEFAULT NULL,
  `Holder_Make` varchar(45) DEFAULT NULL,
  `Holder_Make_Permission` varchar(1) DEFAULT NULL,
  PRIMARY KEY (`SNo`),
  KEY `2_index` (`2`),
  KEY `4_index` (`4`),
  KEY `6_index` (`6`),
  KEY `8_index` (`8`),
  KEY `10_index` (`10`),
  KEY `13_index` (`13`),
  KEY `16_index` (`16`),
  KEY `18_index` (`18`),
  KEY `20_index` (`20`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_misc`
--

LOCK TABLES `settings_misc` WRITE;
/*!40000 ALTER TABLE `settings_misc` DISABLE KEYS */;
INSERT INTO `settings_misc` VALUES (1,'Rough Boring',NULL,' UNKNOWN',NULL,'Roughing',NULL,'No.s',NULL,'Regrindable',NULL,'BT-30','N',NULL,'BT-30','N',NULL,'Metric',NULL,'No.s',NULL,'Yes',NULL,'Millstar','Y'),(2,'Finish Boring',NULL,'MILLSTAR',NULL,'Finishing',NULL,'SET',NULL,'Non Regrindable',NULL,'BBT-30','N',NULL,'BBT-30','N',NULL,'Inch',NULL,'Set',NULL,'No',NULL,'SYIC','Y'),(3,'Rough + Finish Boring',NULL,'YG1',NULL,'Common',NULL,NULL,NULL,NULL,NULL,'BT-40','Y',NULL,'BT-40','Y',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'YG1','Y'),(4,'Rough + Finish Boring + Chamfer',NULL,'WOLF',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BBT-40','Y',NULL,'BBT-40','Y',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Alberti','Y'),(5,'Back Boring',NULL,'SST',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BT-50','N',NULL,'BT-50','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Gerardi','Y'),(6,'Special Boring',NULL,'TGT',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BBT-50','N',NULL,'BBT-50','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Schunk','N'),(7,NULL,NULL,'NAYANA',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'CAT-40','N',NULL,'HSK-50A','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Regofix','N'),(8,NULL,NULL,'NANOMILL',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'CAT-50','N',NULL,'HSK-63A','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(9,NULL,NULL,'SPIRAL',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'HSK-63A','N',NULL,'HSK-100A','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(10,NULL,NULL,'BRIGHT',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'HSK100-A','N',NULL,'CAT-40','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(11,NULL,NULL,'SYIC',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'SK40','N',NULL,'CAT-50','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(12,NULL,NULL,'DTS',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'SK-40','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(13,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'SK-50','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(14,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'MT-1','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(15,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'MT-2','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL),(16,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'MT-3','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL);
/*!40000 ALTER TABLE `settings_misc` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_packing_unit`
--

DROP TABLE IF EXISTS `settings_packing_unit`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_packing_unit` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Unit` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_packing_unit`
--

LOCK TABLES `settings_packing_unit` WRITE;
/*!40000 ALTER TABLE `settings_packing_unit` DISABLE KEYS */;
INSERT INTO `settings_packing_unit` VALUES (1,'No.s'),(2,'SET');
/*!40000 ALTER TABLE `settings_packing_unit` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_regrind_status`
--

DROP TABLE IF EXISTS `settings_regrind_status`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_regrind_status` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `status` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8 COMMENT='STATUS OF REGRINDABILITY OF THE TOOL TYPE';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_regrind_status`
--

LOCK TABLES `settings_regrind_status` WRITE;
/*!40000 ALTER TABLE `settings_regrind_status` DISABLE KEYS */;
INSERT INTO `settings_regrind_status` VALUES (1,'Regrindable'),(2,'Non Regrindable');
/*!40000 ALTER TABLE `settings_regrind_status` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_shellmill_type`
--

DROP TABLE IF EXISTS `settings_shellmill_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_shellmill_type` (
  `eid` int(5) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_shellmill_type`
--

LOCK TABLES `settings_shellmill_type` WRITE;
/*!40000 ALTER TABLE `settings_shellmill_type` DISABLE KEYS */;
INSERT INTO `settings_shellmill_type` VALUES (1,'Facemill Cutter'),(2,'Back Taper Cutter'),(3,'Square Shoulder Cutter'),(4,'Round Insert Cutter'),(5,'High Feed Cutter'),(6,'Drilling Cutter'),(7,'U-Drill Cutter'),(8,'T-Slot Cutter'),(9,'Special Insert Cutter'),(10,'ISO Milling Insert Cutter');
/*!40000 ALTER TABLE `settings_shellmill_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_spindle_taper`
--

DROP TABLE IF EXISTS `settings_spindle_taper`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_spindle_taper` (
  `taper` varchar(8) NOT NULL,
  `permission` varchar(1) DEFAULT NULL,
  PRIMARY KEY (`taper`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_spindle_taper`
--

LOCK TABLES `settings_spindle_taper` WRITE;
/*!40000 ALTER TABLE `settings_spindle_taper` DISABLE KEYS */;
INSERT INTO `settings_spindle_taper` VALUES ('BBT-30','N'),('BBT-40','Y'),('BBT-50','N'),('BT-30','N'),('BT-40','Y'),('BT-50','N'),('CAT-40','N'),('CAT-50','N'),('HSK-63A','N'),('HSK100-A','N'),('SK40','N');
/*!40000 ALTER TABLE `settings_spindle_taper` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_thread_type`
--

DROP TABLE IF EXISTS `settings_thread_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_thread_type` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_thread_type`
--

LOCK TABLES `settings_thread_type` WRITE;
/*!40000 ALTER TABLE `settings_thread_type` DISABLE KEYS */;
INSERT INTO `settings_thread_type` VALUES (1,'METRIC'),(2,'UN'),(3,'UNC'),(4,'UNF'),(5,'UNEF'),(6,'UNJ'),(7,'UNJC'),(8,'UNJF'),(9,'UNJEF');
/*!40000 ALTER TABLE `settings_thread_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_threads`
--

DROP TABLE IF EXISTS `settings_threads`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_threads` (
  `SNo` int(11) NOT NULL,
  `Thread_Type` varchar(15) DEFAULT NULL,
  `2` varchar(1) DEFAULT NULL,
  `Thread_Spec_Inch` varchar(20) DEFAULT NULL,
  `4` varchar(1) DEFAULT NULL,
  `Thread_Spec_Metric` varchar(20) DEFAULT NULL,
  `6` varchar(1) DEFAULT NULL,
  `Thread_Tolerance_Inch` varchar(5) DEFAULT NULL,
  `8` varchar(1) DEFAULT NULL,
  `Thread_Tolerance_Metric` varchar(5) DEFAULT NULL,
  PRIMARY KEY (`SNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COMMENT='THREADS RELATED SETTINGS DATA';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_threads`
--

LOCK TABLES `settings_threads` WRITE;
/*!40000 ALTER TABLE `settings_threads` DISABLE KEYS */;
INSERT INTO `settings_threads` VALUES (1,'METRIC',NULL,'#2 - 56',NULL,'M1.5 x 0.35',NULL,'2B',NULL,'4H'),(2,'UN',NULL,'#4 - 40',NULL,'M2 x 0.4',NULL,'3B',NULL,'5H'),(3,'UNC',NULL,'#6 - 32',NULL,'M2.5 x 0.45',NULL,NULL,NULL,'6H'),(4,'UNF',NULL,'#8 - 32',NULL,'M3 x 0.5',NULL,NULL,NULL,NULL),(5,'UNEF',NULL,'#10 - 34',NULL,'M3.5 x 0.6',NULL,NULL,NULL,NULL),(6,'UNJ',NULL,'#10 - 28',NULL,'M4 x 0.7',NULL,NULL,NULL,NULL),(7,'UNJC',NULL,'#10 - 32',NULL,'M5 x 0.8',NULL,NULL,NULL,NULL),(8,'UNJF',NULL,'1/4 - 28',NULL,'M6 x 1',NULL,NULL,NULL,NULL),(9,'UNJEF',NULL,'1/4 - 32',NULL,'M6 x 0.5',NULL,NULL,NULL,NULL),(10,NULL,NULL,'5/16 - 18',NULL,'M8 x 0.75',NULL,NULL,NULL,NULL),(11,NULL,NULL,'5/16 - 24',NULL,'M8 x 1.25',NULL,NULL,NULL,NULL),(12,NULL,NULL,'5/16 - 32',NULL,'M10 x 1.5',NULL,NULL,NULL,NULL),(13,NULL,NULL,'3/8 - 16',NULL,'M10 x 1.25',NULL,NULL,NULL,NULL),(14,NULL,NULL,'3/8 - 24',NULL,'M12 x 1.75',NULL,NULL,NULL,NULL),(15,NULL,NULL,'7/16 - 14',NULL,'M12 x 1.25',NULL,NULL,NULL,NULL),(16,NULL,NULL,'7/16 - 20',NULL,'M14 x 2',NULL,NULL,NULL,NULL),(17,NULL,NULL,'9/16 - 12',NULL,'M14 x 1.5',NULL,NULL,NULL,NULL),(18,NULL,NULL,'9/16 - 18',NULL,'M16 x 2',NULL,NULL,NULL,NULL),(19,NULL,NULL,'5/8 - 11',NULL,'M16 x 1.5',NULL,NULL,NULL,NULL),(20,NULL,NULL,'5/8 - 12',NULL,NULL,NULL,NULL,NULL,NULL),(21,NULL,NULL,'5/8 - 18',NULL,NULL,NULL,NULL,NULL,NULL),(22,NULL,NULL,'3/4 - 10',NULL,NULL,NULL,NULL,NULL,NULL),(23,NULL,NULL,'3/4 - 12',NULL,NULL,NULL,NULL,NULL,NULL),(24,NULL,NULL,'3/4 - 16',NULL,NULL,NULL,NULL,NULL,NULL),(25,NULL,NULL,'3/4 - 20',NULL,NULL,NULL,NULL,NULL,NULL),(26,NULL,NULL,'7/8 - 9',NULL,NULL,NULL,NULL,NULL,NULL),(27,NULL,NULL,'7/8 - 12',NULL,NULL,NULL,NULL,NULL,NULL),(28,NULL,NULL,'7/8 - 14',NULL,NULL,NULL,NULL,NULL,NULL),(29,NULL,NULL,'7/8 - 16',NULL,NULL,NULL,NULL,NULL,NULL),(30,NULL,NULL,'7/8 - 20',NULL,NULL,NULL,NULL,NULL,NULL),(31,NULL,NULL,'1 - 8',NULL,NULL,NULL,NULL,NULL,NULL),(32,NULL,NULL,'1 - 12',NULL,NULL,NULL,NULL,NULL,NULL),(33,NULL,NULL,'1 - 20',NULL,NULL,NULL,NULL,NULL,NULL);
/*!40000 ALTER TABLE `settings_threads` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_threadspec_inch`
--

DROP TABLE IF EXISTS `settings_threadspec_inch`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_threadspec_inch` (
  `eid` int(11) NOT NULL,
  `Spec` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_threadspec_inch`
--

LOCK TABLES `settings_threadspec_inch` WRITE;
/*!40000 ALTER TABLE `settings_threadspec_inch` DISABLE KEYS */;
INSERT INTO `settings_threadspec_inch` VALUES (1,'#2 - 56'),(2,'#4 - 40'),(3,'#6 - 32'),(4,'#8 - 32'),(5,'#10 - 34'),(6,'#10 - 28'),(7,'#10 - 32'),(8,'1/4 - 28'),(9,'1/4 - 32'),(10,'5/16 - 18'),(11,'5/16 - 24'),(12,'5/16 - 32'),(13,'3/8 - 16'),(14,'3/8 - 24'),(15,'7/16 - 14'),(16,'7/16 - 20'),(17,'9/16 - 12'),(18,'9/16 - 18'),(19,'5/8 - 11'),(20,'5/8 - 12'),(21,'5/8 - 18'),(22,'3/4 - 10'),(23,'3/4 - 12'),(24,'3/4 - 16'),(25,'3/4 - 20'),(26,'7/8 - 9'),(27,'7/8 - 12'),(28,'7/8 - 14'),(29,'7/8 - 16'),(30,'7/8 - 20'),(31,'1 - 8'),(32,'1 - 12'),(33,'1 - 20');
/*!40000 ALTER TABLE `settings_threadspec_inch` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_threadspec_metric`
--

DROP TABLE IF EXISTS `settings_threadspec_metric`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_threadspec_metric` (
  `eid` int(11) NOT NULL,
  `Spec` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_threadspec_metric`
--

LOCK TABLES `settings_threadspec_metric` WRITE;
/*!40000 ALTER TABLE `settings_threadspec_metric` DISABLE KEYS */;
INSERT INTO `settings_threadspec_metric` VALUES (1,'M1.5 x 0.35'),(2,'M2 x 0.4'),(3,'M2.5 x 0.45'),(4,'M3 x 0.5'),(5,'M3.5 x 0.6'),(6,'M4 x 0.7'),(7,'M5 x 0.8'),(8,'M6 x 1'),(9,'M6 x 0.5'),(10,'M8 x 0.75'),(11,'M8 x 1.25'),(12,'M10 x 1.5'),(13,'M10 x 1.25'),(14,'M12 x 1.75'),(15,'M12 x 1.25'),(16,'M14 x 2'),(17,'M14 x 1.5'),(18,'M16 x 2'),(19,'M16 x 1.5');
/*!40000 ALTER TABLE `settings_threadspec_metric` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_threadtolerance_inch`
--

DROP TABLE IF EXISTS `settings_threadtolerance_inch`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_threadtolerance_inch` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Spec` varchar(10) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_threadtolerance_inch`
--

LOCK TABLES `settings_threadtolerance_inch` WRITE;
/*!40000 ALTER TABLE `settings_threadtolerance_inch` DISABLE KEYS */;
INSERT INTO `settings_threadtolerance_inch` VALUES (1,'2B'),(2,'3B');
/*!40000 ALTER TABLE `settings_threadtolerance_inch` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_threadtolerance_metric`
--

DROP TABLE IF EXISTS `settings_threadtolerance_metric`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_threadtolerance_metric` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Spec` varchar(10) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_threadtolerance_metric`
--

LOCK TABLES `settings_threadtolerance_metric` WRITE;
/*!40000 ALTER TABLE `settings_threadtolerance_metric` DISABLE KEYS */;
INSERT INTO `settings_threadtolerance_metric` VALUES (1,'4H'),(2,'5H'),(3,'6H');
/*!40000 ALTER TABLE `settings_threadtolerance_metric` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_coating`
--

DROP TABLE IF EXISTS `settings_tool_coating`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_coating` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Coating` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_coating`
--

LOCK TABLES `settings_tool_coating` WRITE;
/*!40000 ALTER TABLE `settings_tool_coating` DISABLE KEYS */;
INSERT INTO `settings_tool_coating` VALUES (1,'UNCOATED'),(2,'TLN'),(3,'TiN'),(4,'HSN'),(5,'MX'),(6,'DMD'),(7,'DLC'),(8,'PCD'),(9,'AlTiN');
/*!40000 ALTER TABLE `settings_tool_coating` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_holder_collet`
--

DROP TABLE IF EXISTS `settings_tool_holder_collet`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_holder_collet` (
  `SNo` int(11) NOT NULL,
  `Holder_Type` varchar(50) DEFAULT NULL,
  `UID` varchar(3) DEFAULT NULL,
  `Holder_UID` varchar(3) DEFAULT NULL,
  `Units` varchar(1) DEFAULT NULL,
  `Make` varchar(20) DEFAULT NULL,
  `Max_Dia` varchar(10) DEFAULT NULL,
  `Range` decimal(65,4) DEFAULT NULL,
  `Nose_Dia` varchar(10) DEFAULT NULL,
  `Collet_Code` varchar(20) DEFAULT NULL,
  `Remarks` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`SNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_holder_collet`
--

LOCK TABLES `settings_tool_holder_collet` WRITE;
/*!40000 ALTER TABLE `settings_tool_holder_collet` DISABLE KEYS */;
INSERT INTO `settings_tool_holder_collet` VALUES (1,'ER8','001','101','M','GENERIC','1',0.0000,NULL,'G',NULL),(2,'ER8','002','101','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(3,'ER8','003','101','M','GENERIC','2',0.5000,NULL,'G',NULL),(4,'ER8','004','101','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(5,'ER8','005','101','M','GENERIC','3',0.5000,NULL,'G',NULL),(6,'ER8','006','101','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(7,'ER8','007','101','M','GENERIC','4',0.5000,NULL,'G',NULL),(8,'ER8','008','101','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(9,'ER8','009','101','M','GENERIC','5',0.5000,NULL,'G',NULL),(10,'ER8','010','101','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(11,'ER8','011','101','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(12,'ER8','012','101','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(13,'ER8','013','101','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(14,'ER8','014','101','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(15,'ER11','001','103','M','GENERIC','1',0.5000,NULL,'G',NULL),(16,'ER11','002','103','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(17,'ER11','003','103','M','GENERIC','2',0.5000,NULL,'G',NULL),(18,'ER11','004','103','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(19,'ER11','005','103','M','GENERIC','3',0.5000,NULL,'G',NULL),(20,'ER11','006','103','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(21,'ER11','007','103','M','GENERIC','4',0.5000,NULL,'G',NULL),(22,'ER11','008','103','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(23,'ER11','009','103','M','GENERIC','5',0.5000,NULL,'G',NULL),(24,'ER11','010','103','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(25,'ER11','011','103','M','GENERIC','6',0.5000,NULL,'G',NULL),(26,'ER11','012','103','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(27,'ER11','013','103','M','GENERIC','7',0.5000,NULL,'G',NULL),(28,'ER11','014','103','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(29,'ER11','015','103','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(30,'ER11','016','103','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(31,'ER11','017','103','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(32,'ER11','018','103','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(33,'ER16','001','105','M','GENERIC','1',0.5000,NULL,'G',NULL),(34,'ER16','002','105','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(35,'ER16','003','105','M','GENERIC','2',0.5000,NULL,'G',NULL),(36,'ER16','004','105','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(37,'ER16','005','105','M','GENERIC','3',0.5000,NULL,'G',NULL),(38,'ER16','006','105','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(39,'ER16','007','105','M','GENERIC','4',0.5000,NULL,'G',NULL),(40,'ER16','008','105','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(41,'ER16','009','105','M','GENERIC','5',0.5000,NULL,'G',NULL),(42,'ER16','010','105','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(43,'ER16','011','105','M','GENERIC','6',0.5000,NULL,'G',NULL),(44,'ER16','012','105','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(45,'ER16','013','105','M','GENERIC','7',0.5000,NULL,'G',NULL),(46,'ER16','014','105','M','GENERIC','7.5',0.5000,NULL,'G',NULL),(47,'ER16','015','105','M','GENERIC','8',0.5000,NULL,'G',NULL),(48,'ER16','016','105','M','GENERIC','8.5',0.5000,NULL,'G',NULL),(49,'ER16','017','105','M','GENERIC','9',0.5000,NULL,'G',NULL),(50,'ER16','018','105','M','GENERIC','9.5',0.5000,NULL,'G',NULL),(51,'ER16','019','105','M','GENERIC','10',0.5000,NULL,'G',NULL),(52,'ER16','020','105','I','GENERIC','1/32',0.0190,NULL,'G',NULL),(53,'ER16','021','105','I','GENERIC','3/64',0.0190,NULL,'G',NULL),(54,'ER16','022','105','I','GENERIC','1/16',0.0190,NULL,'G',NULL),(55,'ER16','023','105','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(56,'ER16','024','105','I','GENERIC','7/64',0.0190,NULL,'G',NULL),(57,'ER16','025','105','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(58,'ER16','026','105','I','GENERIC','9/64',0.0190,NULL,'G',NULL),(59,'ER16','027','105','I','GENERIC','5/32',0.0190,NULL,'G',NULL),(60,'ER16','028','105','I','GENERIC','11/64',0.0190,NULL,'G',NULL),(61,'ER16','029','105','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(62,'ER16','030','105','I','GENERIC','13/64',0.0190,NULL,'G',NULL),(63,'ER16','031','105','I','GENERIC','7/32',0.0190,NULL,'G',NULL),(64,'ER16','032','105','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(65,'ER16','033','105','I','GENERIC','17/64',0.0190,NULL,'G',NULL),(66,'ER16','034','105','I','GENERIC','9/32',0.0190,NULL,'G',NULL),(67,'ER16','035','105','I','GENERIC','19/64',0.0190,NULL,'G',NULL),(68,'ER16','036','105','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(69,'ER16','037','105','I','GENERIC','21/64',0.0190,NULL,'G',NULL),(70,'ER16','038','105','I','GENERIC','11/32',0.0190,NULL,'G',NULL),(71,'ER16','039','105','I','GENERIC','23/64',0.0190,NULL,'G',NULL),(72,'ER16','040','105','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(73,'ER16','041','105','I','GENERIC','13/32',0.0190,NULL,'G',NULL),(74,'ER16','042','105','I','GENERIC','7/16',0.0190,NULL,'G',NULL),(75,'ER20','001','107','M','GENERIC','1',0.5000,NULL,'G',NULL),(76,'ER20','002','107','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(77,'ER20','003','107','M','GENERIC','2',0.5000,NULL,'G',NULL),(78,'ER20','004','107','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(79,'ER20','005','107','M','GENERIC','3',0.5000,NULL,'G',NULL),(80,'ER20','006','107','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(81,'ER20','007','107','M','GENERIC','4',0.5000,NULL,'G',NULL),(82,'ER20','008','107','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(83,'ER20','009','107','M','GENERIC','5',0.5000,NULL,'G',NULL),(84,'ER20','010','107','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(85,'ER20','011','107','M','GENERIC','6',0.5000,NULL,'G',NULL),(86,'ER20','012','107','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(87,'ER20','013','107','M','GENERIC','7',0.5000,NULL,'G',NULL),(88,'ER20','014','107','M','GENERIC','7.5',0.5000,NULL,'G',NULL),(89,'ER20','015','107','M','GENERIC','8',0.5000,NULL,'G',NULL),(90,'ER20','016','107','M','GENERIC','8.5',0.5000,NULL,'G',NULL),(91,'ER20','017','107','M','GENERIC','9',0.5000,NULL,'G',NULL),(92,'ER20','018','107','M','GENERIC','9.5',0.5000,NULL,'G',NULL),(93,'ER20','019','107','M','GENERIC','10',0.5000,NULL,'G',NULL),(94,'ER20','020','107','M','GENERIC','10.5',0.5000,NULL,'G',NULL),(95,'ER20','021','107','M','GENERIC','11',0.5000,NULL,'G',NULL),(96,'ER20','022','107','M','GENERIC','11.5',0.5000,NULL,'G',NULL),(97,'ER20','023','107','M','GENERIC','12',0.5000,NULL,'G',NULL),(98,'ER20','024','107','M','GENERIC','12.5',0.5000,NULL,'G',NULL),(99,'ER20','025','107','M','GENERIC','13',0.5000,NULL,'G',NULL),(100,'ER20','026','107','I','GENERIC','3/64',0.0190,NULL,'G',NULL),(101,'ER20','027','107','I','GENERIC','1/16',0.0190,NULL,'G',NULL),(102,'ER20','028','107','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(103,'ER20','029','107','I','GENERIC','7/64',0.0190,NULL,'G',NULL),(104,'ER20','030','107','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(105,'ER20','031','107','I','GENERIC','9/64',0.0190,NULL,'G',NULL),(106,'ER20','032','107','I','GENERIC','5/32',0.0190,NULL,'G',NULL),(107,'ER20','033','107','I','GENERIC','11/64',0.0190,NULL,'G',NULL),(108,'ER20','034','107','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(109,'ER20','035','107','I','GENERIC','13/64',0.0190,NULL,'G',NULL),(110,'ER20','036','107','I','GENERIC','7/32',0.0190,NULL,'G',NULL),(111,'ER20','037','107','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(112,'ER20','038','107','I','GENERIC','17/64',0.0190,NULL,'G',NULL),(113,'ER20','039','107','I','GENERIC','9/32',0.0190,NULL,'G',NULL),(114,'ER20','040','107','I','GENERIC','19/64',0.0190,NULL,'G',NULL),(115,'ER20','041','107','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(116,'ER20','042','107','I','GENERIC','21/64',0.0190,NULL,'G',NULL),(117,'ER20','043','107','I','GENERIC','11/32',0.0190,NULL,'G',NULL),(118,'ER20','044','107','I','GENERIC','23/64',0.0190,NULL,'G',NULL),(119,'ER20','045','107','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(120,'ER20','046','107','I','GENERIC','13/32',0.0190,NULL,'G',NULL),(121,'ER20','047','107','I','GENERIC','27/64',0.0190,NULL,'G',NULL),(122,'ER20','048','107','I','GENERIC','7/16',0.0190,NULL,'G',NULL),(123,'ER20','049','107','I','GENERIC','29/64',0.0190,NULL,'G',NULL),(124,'ER20','050','107','I','GENERIC','15/32',0.0190,NULL,'G',NULL),(125,'ER20','051','107','I','GENERIC','31/64',0.0190,NULL,'G',NULL),(126,'ER20','052','107','I','GENERIC','1/2',0.0190,NULL,'G',NULL),(127,'ER20','053','107','I','GENERIC','9/16',0.0190,NULL,'G',NULL),(128,'ER25','001','109','M','GENERIC','1',0.5000,NULL,'G',NULL),(129,'ER25','002','109','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(130,'ER25','003','109','M','GENERIC','2',0.5000,NULL,'G',NULL),(131,'ER25','004','109','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(132,'ER25','005','109','M','GENERIC','3',0.5000,NULL,'G',NULL),(133,'ER25','006','109','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(134,'ER25','007','109','M','GENERIC','4',0.5000,NULL,'G',NULL),(135,'ER25','008','109','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(136,'ER25','009','109','M','GENERIC','5',0.5000,NULL,'G',NULL),(137,'ER25','010','109','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(138,'ER25','011','109','M','GENERIC','6',0.5000,NULL,'G',NULL),(139,'ER25','012','109','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(140,'ER25','013','109','M','GENERIC','7',0.5000,NULL,'G',NULL),(141,'ER25','014','109','M','GENERIC','7.5',0.5000,NULL,'G',NULL),(142,'ER25','015','109','M','GENERIC','8',0.5000,NULL,'G',NULL),(143,'ER25','016','109','M','GENERIC','8.5',0.5000,NULL,'G',NULL),(144,'ER25','017','109','M','GENERIC','9',0.5000,NULL,'G',NULL),(145,'ER25','018','109','M','GENERIC','9.5',0.5000,NULL,'G',NULL),(146,'ER25','019','109','M','GENERIC','10',0.5000,NULL,'G',NULL),(147,'ER25','020','109','M','GENERIC','10.5',0.5000,NULL,'G',NULL),(148,'ER25','021','109','M','GENERIC','11',0.5000,NULL,'G',NULL),(149,'ER25','022','109','M','GENERIC','11.5',0.5000,NULL,'G',NULL),(150,'ER25','023','109','M','GENERIC','12',0.5000,NULL,'G',NULL),(151,'ER25','024','109','M','GENERIC','12.5',0.5000,NULL,'G',NULL),(152,'ER25','025','109','M','GENERIC','13',0.5000,NULL,'G',NULL),(153,'ER25','026','109','M','GENERIC','13.5',0.5000,NULL,'G',NULL),(154,'ER25','027','109','M','GENERIC','14',0.5000,NULL,'G',NULL),(155,'ER25','028','109','M','GENERIC','14.5',0.5000,NULL,'G',NULL),(156,'ER25','029','109','M','GENERIC','15',0.5000,NULL,'G',NULL),(157,'ER25','030','109','M','GENERIC','15.5',0.5000,NULL,'G',NULL),(158,'ER25','031','109','M','GENERIC','16',0.5000,NULL,'G',NULL),(159,'ER25','032','109','I','GENERIC','3/64',0.0190,NULL,'G',NULL),(160,'ER25','033','109','I','GENERIC','1/16',0.0190,NULL,'G',NULL),(161,'ER25','034','109','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(162,'ER25','035','109','I','GENERIC','7/64',0.0190,NULL,'G',NULL),(163,'ER25','036','109','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(164,'ER25','037','109','I','GENERIC','9/64',0.0190,NULL,'G',NULL),(165,'ER25','038','109','I','GENERIC','5/32',0.0190,NULL,'G',NULL),(166,'ER25','039','109','I','GENERIC','11/64',0.0190,NULL,'G',NULL),(167,'ER25','040','109','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(168,'ER25','041','109','I','GENERIC','13/64',0.0190,NULL,'G',NULL),(169,'ER25','042','109','I','GENERIC','7/32',0.0190,NULL,'G',NULL),(170,'ER25','043','109','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(171,'ER25','044','109','I','GENERIC','17/64',0.0190,NULL,'G',NULL),(172,'ER25','045','109','I','GENERIC','9/32',0.0190,NULL,'G',NULL),(173,'ER25','046','109','I','GENERIC','19/64',0.0190,NULL,'G',NULL),(174,'ER25','047','109','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(175,'ER25','048','109','I','GENERIC','21/64',0.0190,NULL,'G',NULL),(176,'ER25','049','109','I','GENERIC','11/32',0.0190,NULL,'G',NULL),(177,'ER25','050','109','I','GENERIC','23/64',0.0190,NULL,'G',NULL),(178,'ER25','051','109','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(179,'ER25','052','109','I','GENERIC','13/32',0.0190,NULL,'G',NULL),(180,'ER25','053','109','I','GENERIC','27/64',0.0190,NULL,'G',NULL),(181,'ER25','054','109','I','GENERIC','7/16',0.0190,NULL,'G',NULL),(182,'ER25','055','109','I','GENERIC','29/64',0.0190,NULL,'G',NULL),(183,'ER25','056','109','I','GENERIC','15/32',0.0190,NULL,'G',NULL),(184,'ER25','057','109','I','GENERIC','31/64',0.0190,NULL,'G',NULL),(185,'ER25','058','109','I','GENERIC','1/2',0.0190,NULL,'G',NULL),(186,'ER25','059','109','I','GENERIC','9/16',0.0190,NULL,'G',NULL),(187,'ER25','060','109','I','GENERIC','37/64',0.0190,NULL,'G',NULL),(188,'ER25','061','109','I','GENERIC','19/32',0.0190,NULL,'G',NULL),(189,'ER25','062','109','I','GENERIC','39/64',0.0190,NULL,'G',NULL),(190,'ER25','063','109','I','GENERIC','5/8',0.0190,NULL,'G',NULL),(191,'ER25','064','109','I','GENERIC','11/16',0.0190,NULL,'G',NULL),(192,'ER32','001','111','M','GENERIC','1',0.5000,NULL,'G',NULL),(193,'ER32','002','111','M','GENERIC','1.5',0.5000,NULL,'G',NULL),(194,'ER32','003','111','M','GENERIC','2',0.5000,NULL,'G',NULL),(195,'ER32','004','111','M','GENERIC','2.5',0.5000,NULL,'G',NULL),(196,'ER32','005','111','M','GENERIC','3',0.5000,NULL,'G',NULL),(197,'ER32','006','111','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(198,'ER32','007','111','M','GENERIC','4',0.5000,NULL,'G',NULL),(199,'ER32','008','111','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(200,'ER32','009','111','M','GENERIC','5',0.5000,NULL,'G',NULL),(201,'ER32','010','111','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(202,'ER32','011','111','M','GENERIC','6',0.5000,NULL,'G',NULL),(203,'ER32','012','111','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(204,'ER32','013','111','M','GENERIC','7',0.5000,NULL,'G',NULL),(205,'ER32','014','111','M','GENERIC','7.5',0.5000,NULL,'G',NULL),(206,'ER32','015','111','M','GENERIC','8',0.5000,NULL,'G',NULL),(207,'ER32','016','111','M','GENERIC','8.5',0.5000,NULL,'G',NULL),(208,'ER32','017','111','M','GENERIC','9',0.5000,NULL,'G',NULL),(209,'ER32','018','111','M','GENERIC','9.5',0.5000,NULL,'G',NULL),(210,'ER32','019','111','M','GENERIC','10',0.5000,NULL,'G',NULL),(211,'ER32','020','111','M','GENERIC','10.5',0.5000,NULL,'G',NULL),(212,'ER32','021','111','M','GENERIC','11',0.5000,NULL,'G',NULL),(213,'ER32','022','111','M','GENERIC','11.5',0.5000,NULL,'G',NULL),(214,'ER32','023','111','M','GENERIC','12',0.5000,NULL,'G',NULL),(215,'ER32','024','111','M','GENERIC','12.5',0.5000,NULL,'G',NULL),(216,'ER32','025','111','M','GENERIC','13',0.5000,NULL,'G',NULL),(217,'ER32','026','111','M','GENERIC','13.5',0.5000,NULL,'G',NULL),(218,'ER32','027','111','M','GENERIC','14',0.5000,NULL,'G',NULL),(219,'ER32','028','111','M','GENERIC','14.5',0.5000,NULL,'G',NULL),(220,'ER32','029','111','M','GENERIC','15',0.5000,NULL,'G',NULL),(221,'ER32','030','111','M','GENERIC','15.5',0.5000,NULL,'G',NULL),(222,'ER32','031','111','M','GENERIC','16',0.5000,NULL,'G',NULL),(223,'ER32','032','111','M','GENERIC','16.5',0.5000,NULL,'G',NULL),(224,'ER32','033','111','M','GENERIC','17',0.5000,NULL,'G',NULL),(225,'ER32','034','111','M','GENERIC','17.5',0.5000,NULL,'G',NULL),(226,'ER32','035','111','M','GENERIC','18',0.5000,NULL,'G',NULL),(227,'ER32','036','111','M','GENERIC','18.5',0.5000,NULL,'G',NULL),(228,'ER32','037','111','M','GENERIC','19',0.5000,NULL,'G',NULL),(229,'ER32','038','111','M','GENERIC','19.5',0.5000,NULL,'G',NULL),(230,'ER32','039','111','M','GENERIC','20',0.5000,NULL,'G',NULL),(231,'ER32','040','111','M','GENERIC','20.5',0.5000,NULL,'G',NULL),(232,'ER32','041','111','M','GENERIC','21',0.5000,NULL,'G',NULL),(233,'ER32','042','111','I','GENERIC','3/64',0.0190,NULL,'G',NULL),(234,'ER32','043','111','I','GENERIC','1/16',0.0190,NULL,'G',NULL),(235,'ER32','044','111','I','GENERIC','3/32',0.0190,NULL,'G',NULL),(236,'ER32','045','111','I','GENERIC','7/64',0.0190,NULL,'G',NULL),(237,'ER32','046','111','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(238,'ER32','047','111','I','GENERIC','9/64',0.0190,NULL,'G',NULL),(239,'ER32','048','111','I','GENERIC','5/32',0.0190,NULL,'G',NULL),(240,'ER32','049','111','I','GENERIC','11/64',0.0190,NULL,'G',NULL),(241,'ER32','050','111','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(242,'ER32','051','111','I','GENERIC','13/64',0.0190,NULL,'G',NULL),(243,'ER32','052','111','I','GENERIC','7/32',0.0190,NULL,'G',NULL),(244,'ER32','053','111','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(245,'ER32','054','111','I','GENERIC','17/64',0.0190,NULL,'G',NULL),(246,'ER32','055','111','I','GENERIC','9/32',0.0190,NULL,'G',NULL),(247,'ER32','056','111','I','GENERIC','19/64',0.0190,NULL,'G',NULL),(248,'ER32','057','111','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(249,'ER32','058','111','I','GENERIC','21/64',0.0190,NULL,'G',NULL),(250,'ER32','059','111','I','GENERIC','11/32',0.0190,NULL,'G',NULL),(251,'ER32','060','111','I','GENERIC','23/64',0.0190,NULL,'G',NULL),(252,'ER32','061','111','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(253,'ER32','062','111','I','GENERIC','13/32',0.0190,NULL,'G',NULL),(254,'ER32','063','111','I','GENERIC','27/64',0.0190,NULL,'G',NULL),(255,'ER32','064','111','I','GENERIC','7/16',0.0190,NULL,'G',NULL),(256,'ER32','065','111','I','GENERIC','29/64',0.0190,NULL,'G',NULL),(257,'ER32','066','111','I','GENERIC','15/32',0.0190,NULL,'G',NULL),(258,'ER32','067','111','I','GENERIC','31/64',0.0190,NULL,'G',NULL),(259,'ER32','068','111','I','GENERIC','1/2',0.0190,NULL,'G',NULL),(260,'ER32','069','111','I','GENERIC','9/16',0.0190,NULL,'G',NULL),(261,'ER32','070','111','I','GENERIC','37/64',0.0190,NULL,'G',NULL),(262,'ER32','071','111','I','GENERIC','19/32',0.0190,NULL,'G',NULL),(263,'ER32','072','111','I','GENERIC','39/64',0.0190,NULL,'G',NULL),(264,'ER32','073','111','I','GENERIC','5/8',0.0190,NULL,'G',NULL),(265,'ER32','074','111','I','GENERIC','41/64',0.0190,NULL,'G',NULL),(266,'ER32','075','111','I','GENERIC','21/32',0.0190,NULL,'G',NULL),(267,'ER32','076','111','I','GENERIC','43/64',0.0190,NULL,'G',NULL),(268,'ER32','077','111','I','GENERIC','11/16',0.0190,NULL,'G',NULL),(269,'ER32','078','111','I','GENERIC','23/32',0.0190,NULL,'G',NULL),(270,'ER32','079','111','I','GENERIC','47/64',0.0190,NULL,'G',NULL),(271,'ER32','080','111','I','GENERIC','3/4',0.0190,NULL,'G',NULL),(272,'ER32','081','111','I','GENERIC','25/32',0.0190,NULL,'G',NULL),(273,'ER32','082','111','I','GENERIC','7/8',0.0190,NULL,'G',NULL),(274,'ER40','001','112','M','GENERIC','3',0.5000,NULL,'G',NULL),(275,'ER40','002','112','M','GENERIC','3.5',0.5000,NULL,'G',NULL),(276,'ER40','003','112','M','GENERIC','4',0.5000,NULL,'G',NULL),(277,'ER40','004','112','M','GENERIC','4.5',0.5000,NULL,'G',NULL),(278,'ER40','005','112','M','GENERIC','5',0.5000,NULL,'G',NULL),(279,'ER40','006','112','M','GENERIC','5.5',0.5000,NULL,'G',NULL),(280,'ER40','007','112','M','GENERIC','6',0.5000,NULL,'G',NULL),(281,'ER40','008','112','M','GENERIC','6.5',0.5000,NULL,'G',NULL),(282,'ER40','009','112','M','GENERIC','7',0.5000,NULL,'G',NULL),(283,'ER40','010','112','M','GENERIC','7.5',0.5000,NULL,'G',NULL),(284,'ER40','011','112','M','GENERIC','8',0.5000,NULL,'G',NULL),(285,'ER40','012','112','M','GENERIC','8.5',0.5000,NULL,'G',NULL),(286,'ER40','013','112','M','GENERIC','9',0.5000,NULL,'G',NULL),(287,'ER40','014','112','M','GENERIC','9.5',0.5000,NULL,'G',NULL),(288,'ER40','015','112','M','GENERIC','10',0.5000,NULL,'G',NULL),(289,'ER40','016','112','M','GENERIC','10.5',0.5000,NULL,'G',NULL),(290,'ER40','017','112','M','GENERIC','11',0.5000,NULL,'G',NULL),(291,'ER40','018','112','M','GENERIC','11.5',0.5000,NULL,'G',NULL),(292,'ER40','019','112','M','GENERIC','12',0.5000,NULL,'G',NULL),(293,'ER40','020','112','M','GENERIC','12.5',0.5000,NULL,'G',NULL),(294,'ER40','021','112','M','GENERIC','13',0.5000,NULL,'G',NULL),(295,'ER40','022','112','M','GENERIC','13.5',0.5000,NULL,'G',NULL),(296,'ER40','023','112','M','GENERIC','14',0.5000,NULL,'G',NULL),(297,'ER40','024','112','M','GENERIC','14.5',0.5000,NULL,'G',NULL),(298,'ER40','025','112','M','GENERIC','15',0.5000,NULL,'G',NULL),(299,'ER40','026','112','M','GENERIC','15.5',0.5000,NULL,'G',NULL),(300,'ER40','027','112','M','GENERIC','16',0.5000,NULL,'G',NULL),(301,'ER40','028','112','M','GENERIC','16.5',0.5000,NULL,'G',NULL),(302,'ER40','029','112','M','GENERIC','17',0.5000,NULL,'G',NULL),(303,'ER40','030','112','M','GENERIC','17.5',0.5000,NULL,'G',NULL),(304,'ER40','031','112','M','GENERIC','18',0.5000,NULL,'G',NULL),(305,'ER40','032','112','M','GENERIC','18.5',0.5000,NULL,'G',NULL),(306,'ER40','033','112','M','GENERIC','19',0.5000,NULL,'G',NULL),(307,'ER40','034','112','M','GENERIC','19.5',0.5000,NULL,'G',NULL),(308,'ER40','035','112','M','GENERIC','20',0.5000,NULL,'G',NULL),(309,'ER40','036','112','M','GENERIC','20.5',0.5000,NULL,'G',NULL),(310,'ER40','037','112','M','GENERIC','21',0.5000,NULL,'G',NULL),(311,'ER40','038','112','M','GENERIC','21.5',0.5000,NULL,'G',NULL),(312,'ER40','039','112','M','GENERIC','22',0.5000,NULL,'G',NULL),(313,'ER40','040','112','M','GENERIC','22.5',0.5000,NULL,'G',NULL),(314,'ER40','041','112','M','GENERIC','23',0.5000,NULL,'G',NULL),(315,'ER40','042','112','M','GENERIC','23.5',0.5000,NULL,'G',NULL),(316,'ER40','043','112','M','GENERIC','24',0.5000,NULL,'G',NULL),(317,'ER40','044','112','M','GENERIC','24.5',0.5000,NULL,'G',NULL),(318,'ER40','045','112','M','GENERIC','25',0.5000,NULL,'G',NULL),(319,'ER40','046','112','M','GENERIC','26',0.5000,NULL,'G',NULL),(320,'ER40','047','112','M','GENERIC','27',0.5000,NULL,'G',NULL),(321,'ER40','048','112','M','GENERIC','28',0.5000,NULL,'G',NULL),(322,'ER40','049','112','I','GENERIC','1/8',0.0190,NULL,'G',NULL),(323,'ER40','050','112','I','GENERIC','9/64',0.0190,NULL,'G',NULL),(324,'ER40','051','112','I','GENERIC','5/32',0.0190,NULL,'G',NULL),(325,'ER40','052','112','I','GENERIC','11/64',0.0190,NULL,'G',NULL),(326,'ER40','053','112','I','GENERIC','3/16',0.0190,NULL,'G',NULL),(327,'ER40','054','112','I','GENERIC','13/64',0.0190,NULL,'G',NULL),(328,'ER40','055','112','I','GENERIC','7/32',0.0190,NULL,'G',NULL),(329,'ER40','056','112','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(330,'ER40','057','112','I','GENERIC','17/64',0.0190,NULL,'G',NULL),(331,'ER40','058','112','I','GENERIC','9/32',0.0190,NULL,'G',NULL),(332,'ER40','059','112','I','GENERIC','19/64',0.0190,NULL,'G',NULL),(333,'ER40','060','112','I','GENERIC','5/16',0.0190,NULL,'G',NULL),(334,'ER40','061','112','I','GENERIC','21/64',0.0190,NULL,'G',NULL),(335,'ER40','062','112','I','GENERIC','11/32',0.0190,NULL,'G',NULL),(336,'ER40','063','112','I','GENERIC','23/64',0.0190,NULL,'G',NULL),(337,'ER40','064','112','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(338,'ER40','065','112','I','GENERIC','13/32',0.0190,NULL,'G',NULL),(339,'ER40','066','112','I','GENERIC','27/64',0.0190,NULL,'G',NULL),(340,'ER40','067','112','I','GENERIC','7/16',0.0190,NULL,'G',NULL),(341,'ER40','068','112','I','GENERIC','29/64',0.0190,NULL,'G',NULL),(342,'ER40','069','112','I','GENERIC','15/32',0.0190,NULL,'G',NULL),(343,'ER40','070','112','I','GENERIC','31/64',0.0190,NULL,'G',NULL),(344,'ER40','071','112','I','GENERIC','1/2',0.0190,NULL,'G',NULL),(345,'ER40','072','112','I','GENERIC','9/16',0.0190,NULL,'G',NULL),(346,'ER40','073','112','I','GENERIC','37/64',0.0190,NULL,'G',NULL),(347,'ER40','074','112','I','GENERIC','19/32',0.0190,NULL,'G',NULL),(348,'ER40','075','112','I','GENERIC','39/64',0.0190,NULL,'G',NULL),(349,'ER40','076','112','I','GENERIC','5/8',0.0190,NULL,'G',NULL),(350,'ER40','077','112','I','GENERIC','41/64',0.0190,NULL,'G',NULL),(351,'ER40','078','112','I','GENERIC','21/32',0.0190,NULL,'G',NULL),(352,'ER40','079','112','I','GENERIC','43/64',0.0190,NULL,'G',NULL),(353,'ER40','080','112','I','GENERIC','11/16',0.0190,NULL,'G',NULL),(354,'ER40','081','112','I','GENERIC','23/32',0.0190,NULL,'G',NULL),(355,'ER40','082','112','I','GENERIC','47/64',0.0190,NULL,'G',NULL),(356,'ER40','083','112','I','GENERIC','3/4',0.0190,NULL,'G',NULL),(357,'ER40','084','112','I','GENERIC','25/32',0.0190,NULL,'G',NULL),(358,'ER40','085','112','I','GENERIC','13/16',0.0190,NULL,'G',NULL),(359,'ER40','086','112','I','GENERIC','27/32',0.0190,NULL,'G',NULL),(360,'ER40','087','112','I','GENERIC','7/8',0.0190,NULL,'G',NULL),(361,'ER40','088','112','I','GENERIC','29/32',0.0190,NULL,'G',NULL),(362,'ER40','089','112','I','GENERIC','15/16',0.0190,NULL,'G',NULL),(363,'ER40','090','112','I','GENERIC','31/32',0.0190,NULL,'G',NULL),(364,'ER40','091','112','I','GENERIC','1',0.0190,NULL,'G',NULL),(365,'ER40','092','112','I','GENERIC','1.125',0.0190,NULL,'G',NULL),(366,'ER40','093','112','I','GENERIC','1.1875',0.0190,NULL,'G',NULL),(367,'ER50','001','113','M','GENERIC','6',0.5000,NULL,'G',NULL),(368,'ER50','002','113','M','GENERIC','7',0.5000,NULL,'G',NULL),(369,'ER50','003','113','M','GENERIC','8',0.5000,NULL,'G',NULL),(370,'ER50','004','113','M','GENERIC','9',0.5000,NULL,'G',NULL),(371,'ER50','005','113','M','GENERIC','10',0.5000,NULL,'G',NULL),(372,'ER50','006','113','M','GENERIC','11',0.5000,NULL,'G',NULL),(373,'ER50','007','113','M','GENERIC','12',0.5000,NULL,'G',NULL),(374,'ER50','008','113','M','GENERIC','14',0.5000,NULL,'G',NULL),(375,'ER50','009','113','M','GENERIC','16',0.5000,NULL,'G',NULL),(376,'ER50','010','113','M','GENERIC','18',0.5000,NULL,'G',NULL),(377,'ER50','011','113','M','GENERIC','20',0.5000,NULL,'G',NULL),(378,'ER50','012','113','M','GENERIC','22',0.5000,NULL,'G',NULL),(379,'ER50','013','113','M','GENERIC','24',0.5000,NULL,'G',NULL),(380,'ER50','014','113','M','GENERIC','26',0.5000,NULL,'G',NULL),(381,'ER50','015','113','M','GENERIC','28',0.5000,NULL,'G',NULL),(382,'ER50','016','113','M','GENERIC','30',0.5000,NULL,'G',NULL),(383,'ER50','017','113','M','GENERIC','31',0.5000,NULL,'G',NULL),(384,'ER50','018','113','M','GENERIC','32',0.5000,NULL,'G',NULL),(385,'ER50','019','113','M','GENERIC','34',0.5000,NULL,'G',NULL),(386,'ER50','020','113','I','GENERIC','1/4',0.0190,NULL,'G',NULL),(387,'ER50','021','113','I','GENERIC','3/8',0.0190,NULL,'G',NULL),(388,'ER50','022','113','I','GENERIC','1/2',0.0190,NULL,'G',NULL),(389,'ER50','023','113','I','GENERIC','5/8',0.0190,NULL,'G',NULL),(390,'ER50','024','113','I','GENERIC','3/4',0.0190,NULL,'G',NULL),(391,'ER50','025','113','I','GENERIC','7/8',0.0190,NULL,'G',NULL),(392,'ER50','026','113','I','GENERIC','1',0.0190,NULL,'G',NULL),(393,'ER50','027','113','I','GENERIC','1.25',0.0190,NULL,'G',NULL),(394,'SKS-6','001','114','M','SYIC','1',0.0000,NULL,'SKS-6',NULL),(395,'SKS-6','002','114','M','SYIC','1.5',0.0000,NULL,'SKS-6',NULL),(396,'SKS-6','003','114','M','SYIC','2',0.0000,NULL,'SKS-6',NULL),(397,'SKS-6','004','114','M','SYIC','2.5',0.0000,NULL,'SKS-6',NULL),(398,'SKS-6','005','114','M','SYIC','3',0.0000,NULL,'SKS-6',NULL),(399,'SKS-6','006','114','M','SYIC','3.5',0.0000,NULL,'SKS-6',NULL),(400,'SKS-6','007','114','M','SYIC','4',0.0000,NULL,'SKS-6',NULL),(401,'SKS-6','008','114','M','SYIC','4.5',0.0000,NULL,'SKS-6',NULL),(402,'SKS-6','009','114','M','SYIC','5',0.0000,NULL,'SKS-6',NULL),(403,'SKS-6','010','114','M','SYIC','5.5',0.0000,NULL,'SKS-6',NULL),(404,'SKS-6','011','114','M','SYIC','6',0.0000,NULL,'SKS-6',NULL),(405,'SKS-10','001','115','M','SYIC','2',0.0000,NULL,'SKS-10',NULL),(406,'SKS-10','002','115','M','SYIC','2.5',0.0000,NULL,'SKS-10',NULL),(407,'SKS-10','003','115','M','SYIC','3',0.0000,NULL,'SKS-10',NULL),(408,'SKS-10','004','115','M','SYIC','3.5',0.0000,NULL,'SKS-10',NULL),(409,'SKS-10','005','115','M','SYIC','4',0.0000,NULL,'SKS-10',NULL),(410,'SKS-10','006','115','M','SYIC','4.5',0.0000,NULL,'SKS-10',NULL),(411,'SKS-10','007','115','M','SYIC','5',0.0000,NULL,'SKS-10',NULL),(412,'SKS-10','008','115','M','SYIC','5.5',0.0000,NULL,'SKS-10',NULL),(413,'SKS-10','009','115','M','SYIC','6',0.0000,NULL,'SKS-10',NULL),(414,'SKS-10','010','115','M','SYIC','6.5',0.0000,NULL,'SKS-10',NULL),(415,'SKS-10','011','115','M','SYIC','7',0.0000,NULL,'SKS-10',NULL),(416,'SKS-10','012','115','M','SYIC','7.5',0.0000,NULL,'SKS-10',NULL),(417,'SKS-10','013','115','M','SYIC','8',0.0000,NULL,'SKS-10',NULL),(418,'SKS-10','014','115','M','SYIC','8.5',0.0000,NULL,'SKS-10',NULL),(419,'SKS-10','015','115','M','SYIC','9',0.0000,NULL,'SKS-10',NULL),(420,'SKS-10','016','115','M','SYIC','9.5',0.0000,NULL,'SKS-10',NULL),(421,'SKS-10','017','115','M','SYIC','10',0.0000,NULL,'SKS-10',NULL),(422,'SKS-16','001','116','M','SYIC','3',0.0000,NULL,'SKS-16',NULL),(423,'SKS-16','002','116','M','SYIC','3.5',0.0000,NULL,'SKS-16',NULL),(424,'SKS-16','003','116','M','SYIC','4',0.0000,NULL,'SKS-16',NULL),(425,'SKS-16','004','116','M','SYIC','4.5',0.0000,NULL,'SKS-16',NULL),(426,'SKS-16','005','116','M','SYIC','5',0.0000,NULL,'SKS-16',NULL),(427,'SKS-16','006','116','M','SYIC','5.5',0.0000,NULL,'SKS-16',NULL),(428,'SKS-16','007','116','M','SYIC','6',0.0000,NULL,'SKS-16',NULL),(429,'SKS-16','008','116','M','SYIC','6.5',0.0000,NULL,'SKS-16',NULL),(430,'SKS-16','009','116','M','SYIC','7',0.0000,NULL,'SKS-16',NULL),(431,'SKS-16','010','116','M','SYIC','7.5',0.0000,NULL,'SKS-16',NULL),(432,'SKS-16','011','116','M','SYIC','8',0.0000,NULL,'SKS-16',NULL),(433,'SKS-16','012','116','M','SYIC','8.5',0.0000,NULL,'SKS-16',NULL),(434,'SKS-16','013','116','M','SYIC','9',0.0000,NULL,'SKS-16',NULL),(435,'SKS-16','014','116','M','SYIC','9.5',0.0000,NULL,'SKS-16',NULL),(436,'SKS-16','015','116','M','SYIC','10',0.0000,NULL,'SKS-16',NULL),(437,'SKS-16','016','116','M','SYIC','10.5',0.0000,NULL,'SKS-16',NULL),(438,'SKS-16','017','116','M','SYIC','11',0.0000,NULL,'SKS-16',NULL),(439,'SKS-16','018','116','M','SYIC','11.5',0.0000,NULL,'SKS-16',NULL),(440,'SKS-16','019','116','M','SYIC','12',0.0000,NULL,'SKS-16',NULL),(441,'SKS-16','020','116','M','SYIC','12.5',0.0000,NULL,'SKS-16',NULL),(442,'SKS-16','021','116','M','SYIC','13',0.0000,NULL,'SKS-16',NULL),(443,'SKS-16','022','116','M','SYIC','13.5',0.0000,NULL,'SKS-16',NULL),(444,'SKS-16','023','116','M','SYIC','14',0.0000,NULL,'SKS-16',NULL),(445,'SKS-16','024','116','M','SYIC','14.5',0.0000,NULL,'SKS-16',NULL),(446,'SKS-16','025','116','M','SYIC','15',0.0000,NULL,'SKS-16',NULL),(447,'SKS-16','026','116','M','SYIC','15.5',0.0000,NULL,'SKS-16',NULL),(448,'SKS-16','027','116','M','SYIC','16',0.0000,NULL,'SKS-16',NULL),(449,'SKS-16','028','116','I','SYIC','1/8',0.0000,NULL,'SKS-16',NULL),(450,'SKS-16','029','116','I','SYIC','9/64',0.0000,NULL,'SKS-16',NULL),(451,'SKS-16','030','116','I','SYIC','5/32',0.0000,NULL,'SKS-16',NULL),(452,'SKS-16','031','116','I','SYIC','11/64',0.0000,NULL,'SKS-16',NULL),(453,'SKS-16','032','116','I','SYIC','3/16',0.0000,NULL,'SKS-16',NULL),(454,'SKS-16','033','116','I','SYIC','13/64',0.0000,NULL,'SKS-16',NULL),(455,'SKS-16','034','116','I','SYIC','7/32',0.0000,NULL,'SKS-16',NULL),(456,'SKS-16','035','116','I','SYIC','1/4',0.0000,NULL,'SKS-16',NULL),(457,'SKS-16','036','116','I','SYIC','17/64',0.0000,NULL,'SKS-16',NULL),(458,'SKS-16','037','116','I','SYIC','9/32',0.0000,NULL,'SKS-16',NULL),(459,'SKS-16','038','116','I','SYIC','19/64',0.0000,NULL,'SKS-16',NULL),(460,'SKS-16','039','116','I','SYIC','5/16',0.0000,NULL,'SKS-16',NULL),(461,'SKS-16','040','116','I','SYIC','21/64',0.0000,NULL,'SKS-16',NULL),(462,'SKS-16','041','116','I','SYIC','11/32',0.0000,NULL,'SKS-16',NULL),(463,'SKS-16','042','116','I','SYIC','23/64',0.0000,NULL,'SKS-16',NULL),(464,'SKS-16','043','116','I','SYIC','3/8',0.0000,NULL,'SKS-16',NULL),(465,'SKS-16','044','116','I','SYIC','13/32',0.0000,NULL,'SKS-16',NULL),(466,'SKS-16','045','116','I','SYIC','27/64',0.0000,NULL,'SKS-16',NULL),(467,'SKS-16','046','116','I','SYIC','7/16',0.0000,NULL,'SKS-16',NULL),(468,'SKS-16','047','116','I','SYIC','29/64',0.0000,NULL,'SKS-16',NULL),(469,'SKS-16','048','116','I','SYIC','15/32',0.0000,NULL,'SKS-16',NULL),(470,'SKS-16','049','116','I','SYIC','31/64',0.0000,NULL,'SKS-16',NULL),(471,'SKS-16','050','116','I','SYIC','1/2',0.0000,NULL,'SKS-16',NULL),(472,'SKS-16','051','116','I','SYIC','9/16',0.0000,NULL,'SKS-16',NULL),(473,'SKS-16','052','116','I','SYIC','37/64',0.0000,NULL,'SKS-16',NULL),(474,'SKS-16','053','116','I','SYIC','19/32',0.0000,NULL,'SKS-16',NULL),(475,'SKS-16','054','116','I','SYIC','39/64',0.0000,NULL,'SKS-16',NULL),(476,'SKS-16','055','116','I','SYIC','5/8',0.0000,NULL,'SKS-16',NULL),(477,'SKS-16','056','116','I','SYIC','11/16',0.0000,NULL,'SKS-16',NULL),(478,'SD-16','001','117','M','Millstar','3',0.5000,NULL,'SD-16',NULL),(479,'SD-16','002','117','M','Millstar','3.5',0.5000,NULL,'SD-16',NULL),(480,'SD-16','003','117','M','Millstar','4',0.5000,NULL,'SD-16',NULL),(481,'SD-16','004','117','M','Millstar','4.5',0.5000,NULL,'SD-16',NULL),(482,'SD-16','005','117','M','Millstar','5',0.5000,NULL,'SD-16',NULL),(483,'SD-16','006','117','M','Millstar','5.5',0.5000,NULL,'SD-16',NULL),(484,'SD-16','007','117','M','Millstar','6',0.5000,NULL,'SD-16',NULL),(485,'SD-16','008','117','M','Millstar','6.5',0.5000,NULL,'SD-16',NULL),(486,'SD-16','009','117','M','Millstar','7',0.5000,NULL,'SD-16',NULL),(487,'SD-16','010','117','M','Millstar','7.5',0.5000,NULL,'SD-16',NULL),(488,'SD-16','011','117','M','Millstar','8',0.5000,NULL,'SD-16',NULL),(489,'SD-16','012','117','M','Millstar','8.5',0.5000,NULL,'SD-16',NULL),(490,'SD-16','013','117','M','Millstar','9',0.5000,NULL,'SD-16',NULL),(491,'SD-16','014','117','M','Millstar','9.5',0.5000,NULL,'SD-16',NULL),(492,'SD-16','015','117','M','Millstar','10',0.5000,NULL,'SD-16',NULL),(493,'SD-16','016','117','M','Millstar','10.5',0.5000,NULL,'SD-16',NULL),(494,'SD-16','017','117','M','Millstar','11',0.5000,NULL,'SD-16',NULL),(495,'SD-16','018','117','M','Millstar','11.5',0.5000,NULL,'SD-16',NULL),(496,'SD-16','019','117','M','Millstar','12',0.5000,NULL,'SD-16',NULL),(497,'SD-16','020','117','M','Millstar','12.5',0.5000,NULL,'SD-16',NULL),(498,'SD-16','021','117','M','Millstar','13',0.5000,NULL,'SD-16',NULL),(499,'SD-16','022','117','M','Millstar','13.5',0.5000,NULL,'SD-16',NULL),(500,'SD-16','023','117','M','Millstar','14',0.5000,NULL,'SD-16',NULL),(501,'SD-16','024','117','M','Millstar','14.5',0.5000,NULL,'SD-16',NULL),(502,'SD-16','025','117','M','Millstar','15',0.5000,NULL,'SD-16',NULL),(503,'SD-16','026','117','M','Millstar','15.5',0.5000,NULL,'SD-16',NULL),(504,'SD-16','027','117','M','Millstar','16',0.5000,NULL,'SD-16',NULL),(505,'SD-16','028','117','I','Millstar','1/8',0.5000,NULL,'SD-16',NULL),(506,'SD-16','029','117','I','Millstar','9/64',0.5000,NULL,'SD-16',NULL),(507,'SD-16','030','117','I','Millstar','5/32',0.5000,NULL,'SD-16',NULL),(508,'SD-16','031','117','I','Millstar','11/64',0.5000,NULL,'SD-16',NULL),(509,'SD-16','032','117','I','Millstar','3/16',0.5000,NULL,'SD-16',NULL),(510,'SD-16','033','117','I','Millstar','13/64',0.5000,NULL,'SD-16',NULL),(511,'SD-16','034','117','I','Millstar','7/32',0.5000,NULL,'SD-16',NULL),(512,'SD-16','035','117','I','Millstar','1/4',0.5000,NULL,'SD-16',NULL),(513,'SD-16','036','117','I','Millstar','17/64',0.5000,NULL,'SD-16',NULL),(514,'SD-16','037','117','I','Millstar','9/32',0.5000,NULL,'SD-16',NULL),(515,'SD-16','038','117','I','Millstar','19/64',0.5000,NULL,'SD-16',NULL),(516,'SD-16','039','117','I','Millstar','5/16',0.5000,NULL,'SD-16',NULL),(517,'SD-16','040','117','I','Millstar','21/64',0.5000,NULL,'SD-16',NULL),(518,'SD-16','041','117','I','Millstar','11/32',0.5000,NULL,'SD-16',NULL),(519,'SD-16','042','117','I','Millstar','23/64',0.5000,NULL,'SD-16',NULL),(520,'SD-16','043','117','I','Millstar','3/8',0.5000,NULL,'SD-16',NULL),(521,'SD-16','044','117','I','Millstar','13/32',0.5000,NULL,'SD-16',NULL),(522,'SD-16','045','117','I','Millstar','27/64',0.5000,NULL,'SD-16',NULL),(523,'SD-16','046','117','I','Millstar','7/16',0.5000,NULL,'SD-16',NULL),(524,'SD-16','047','117','I','Millstar','29/64',0.5000,NULL,'SD-16',NULL),(525,'SD-16','048','117','I','Millstar','15/32',0.5000,NULL,'SD-16',NULL),(526,'SD-16','049','117','I','Millstar','31/64',0.5000,NULL,'SD-16',NULL),(527,'SD-16','050','117','I','Millstar','1/2',0.5000,NULL,'SD-16',NULL),(528,'SD-16','051','117','I','Millstar','9/16',0.5000,NULL,'SD-16',NULL),(529,'SD-16','052','117','I','Millstar','37/64',0.5000,NULL,'SD-16',NULL),(530,'SD-16','053','117','I','Millstar','19/32',0.5000,NULL,'SD-16',NULL),(531,'SD-16','054','117','I','Millstar','39/64',0.5000,NULL,'SD-16',NULL),(532,'SD-16','055','117','I','Millstar','5/8',0.5000,NULL,'SD-16',NULL),(533,'SD-16','056','117','I','Millstar','11/16',0.5000,NULL,'SD-16',NULL),(534,'SKS-25','001','118','M','SYIC','3',0.5000,NULL,'SKS-25',NULL),(535,'SKS-25','002','118','M','SYIC','3.5',0.5000,NULL,'SKS-25',NULL),(536,'SKS-25','003','118','M','SYIC','4',0.5000,NULL,'SKS-25',NULL),(537,'SKS-25','004','118','M','SYIC','4.5',0.5000,NULL,'SKS-25',NULL),(538,'SKS-25','005','118','M','SYIC','5',0.5000,NULL,'SKS-25',NULL),(539,'SKS-25','006','118','M','SYIC','5.5',0.5000,NULL,'SKS-25',NULL),(540,'SKS-25','007','118','M','SYIC','6',0.5000,NULL,'SKS-25',NULL),(541,'SKS-25','008','118','M','SYIC','6.5',0.5000,NULL,'SKS-25',NULL),(542,'SKS-25','009','118','M','SYIC','7',0.5000,NULL,'SKS-25',NULL),(543,'SKS-25','010','118','M','SYIC','7.5',0.5000,NULL,'SKS-25',NULL),(544,'SKS-25','011','118','M','SYIC','8',0.5000,NULL,'SKS-25',NULL),(545,'SKS-25','012','118','M','SYIC','8.5',0.5000,NULL,'SKS-25',NULL),(546,'SKS-25','013','118','M','SYIC','9',0.5000,NULL,'SKS-25',NULL),(547,'SKS-25','014','118','M','SYIC','9.5',0.5000,NULL,'SKS-25',NULL),(548,'SKS-25','015','118','M','SYIC','10',0.5000,NULL,'SKS-25',NULL),(549,'SKS-25','016','118','M','SYIC','10.5',0.5000,NULL,'SKS-25',NULL),(550,'SKS-25','017','118','M','SYIC','11',0.5000,NULL,'SKS-25',NULL),(551,'SKS-25','018','118','M','SYIC','11.5',0.5000,NULL,'SKS-25',NULL),(552,'SKS-25','019','118','M','SYIC','12',0.5000,NULL,'SKS-25',NULL),(553,'SKS-25','020','118','M','SYIC','12.5',0.5000,NULL,'SKS-25',NULL),(554,'SKS-25','021','118','M','SYIC','13',0.5000,NULL,'SKS-25',NULL),(555,'SKS-25','022','118','M','SYIC','13.5',0.5000,NULL,'SKS-25',NULL),(556,'SKS-25','023','118','M','SYIC','14',0.5000,NULL,'SKS-25',NULL),(557,'SKS-25','024','118','M','SYIC','14.5',0.5000,NULL,'SKS-25',NULL),(558,'SKS-25','025','118','M','SYIC','15',0.5000,NULL,'SKS-25',NULL),(559,'SKS-25','026','118','M','SYIC','15.5',0.5000,NULL,'SKS-25',NULL),(560,'SKS-25','027','118','M','SYIC','16',0.5000,NULL,'SKS-25',NULL),(561,'SKS-25','028','118','M','SYIC','16.5',0.5000,NULL,'SKS-25',NULL),(562,'SKS-25','029','118','M','SYIC','17',0.5000,NULL,'SKS-25',NULL),(563,'SKS-25','030','118','M','SYIC','17.5',0.5000,NULL,'SKS-25',NULL),(564,'SKS-25','031','118','M','SYIC','18',0.5000,NULL,'SKS-25',NULL),(565,'SKS-25','032','118','M','SYIC','18.5',0.5000,NULL,'SKS-25',NULL),(566,'SKS-25','033','118','M','SYIC','19',0.5000,NULL,'SKS-25',NULL),(567,'SKS-25','034','118','M','SYIC','19.5',0.5000,NULL,'SKS-25',NULL),(568,'SKS-25','035','118','M','SYIC','20',0.5000,NULL,'SKS-25',NULL),(569,'SKS-25','036','118','M','SYIC','20.5',0.5000,NULL,'SKS-25',NULL),(570,'SKS-25','037','118','M','SYIC','21',0.5000,NULL,'SKS-25',NULL),(571,'SKS-25','038','118','M','SYIC','21.5',0.5000,NULL,'SKS-25',NULL),(572,'SKS-25','039','118','M','SYIC','22',0.5000,NULL,'SKS-25',NULL),(573,'SKS-25','040','118','M','SYIC','22.5',0.5000,NULL,'SKS-25',NULL),(574,'SKS-25','041','118','M','SYIC','23',0.5000,NULL,'SKS-25',NULL),(575,'SKS-25','042','118','M','SYIC','23.5',0.5000,NULL,'SKS-25',NULL),(576,'SKS-25','043','118','M','SYIC','24',0.5000,NULL,'SKS-25',NULL),(577,'SKS-25','044','118','M','SYIC','24.5',0.5000,NULL,'SKS-25',NULL),(578,'SKS-25','045','118','M','SYIC','25',0.5000,NULL,'SKS-25',NULL),(579,'SKS-25','046','118','I','SYIC','1/8',0.0190,NULL,'SKS-25',NULL),(580,'SKS-25','047','118','I','SYIC','9/64',0.0190,NULL,'SKS-25',NULL),(581,'SKS-25','048','118','I','SYIC','5/32',0.0190,NULL,'SKS-25',NULL),(582,'SKS-25','049','118','I','SYIC','11/64',0.0190,NULL,'SKS-25',NULL),(583,'SKS-25','050','118','I','SYIC','3/16',0.0190,NULL,'SKS-25',NULL),(584,'SKS-25','051','118','I','SYIC','13/64',0.0190,NULL,'SKS-25',NULL),(585,'SKS-25','052','118','I','SYIC','7/32',0.0190,NULL,'SKS-25',NULL),(586,'SKS-25','053','118','I','SYIC','1/4',0.0190,NULL,'SKS-25',NULL),(587,'SKS-25','054','118','I','SYIC','17/64',0.0190,NULL,'SKS-25',NULL),(588,'SKS-25','055','118','I','SYIC','9/32',0.0190,NULL,'SKS-25',NULL),(589,'SKS-25','056','118','I','SYIC','19/64',0.0190,NULL,'SKS-25',NULL),(590,'SKS-25','057','118','I','SYIC','5/16',0.0190,NULL,'SKS-25',NULL),(591,'SKS-25','058','118','I','SYIC','21/64',0.0190,NULL,'SKS-25',NULL),(592,'SKS-25','059','118','I','SYIC','11/32',0.0190,NULL,'SKS-25',NULL),(593,'SKS-25','060','118','I','SYIC','23/64',0.0190,NULL,'SKS-25',NULL),(594,'SKS-25','061','118','I','SYIC','3/8',0.0190,NULL,'SKS-25',NULL),(595,'SKS-25','062','118','I','SYIC','13/32',0.0190,NULL,'SKS-25',NULL),(596,'SKS-25','063','118','I','SYIC','27/64',0.0190,NULL,'SKS-25',NULL),(597,'SKS-25','064','118','I','SYIC','7/16',0.0190,NULL,'SKS-25',NULL),(598,'SKS-25','065','118','I','SYIC','29/64',0.0190,NULL,'SKS-25',NULL),(599,'SKS-25','066','118','I','SYIC','15/32',0.0190,NULL,'SKS-25',NULL),(600,'SKS-25','067','118','I','SYIC','31/64',0.0190,NULL,'SKS-25',NULL),(601,'SKS-25','068','118','I','SYIC','1/2',0.0190,NULL,'SKS-25',NULL),(602,'SKS-25','069','118','I','SYIC','9/16',0.0190,NULL,'SKS-25',NULL),(603,'SKS-25','070','118','I','SYIC','37/64',0.0190,NULL,'SKS-25',NULL),(604,'SKS-25','071','118','I','SYIC','19/32',0.0190,NULL,'SKS-25',NULL),(605,'SKS-25','072','118','I','SYIC','39/64',0.0190,NULL,'SKS-25',NULL),(606,'SKS-25','073','118','I','SYIC','5/8',0.0190,NULL,'SKS-25',NULL),(607,'SKS-25','074','118','I','SYIC','11/16',0.0190,NULL,'SKS-25',NULL),(608,'SKS-25','075','118','I','SYIC','23/32',0.0190,NULL,'SKS-25',NULL),(609,'SKS-25','076','118','I','SYIC','47/64',0.0190,NULL,'SKS-25',NULL),(610,'SKS-25','077','118','I','SYIC','3/4',0.0190,NULL,'SKS-25',NULL),(611,'SKS-25','078','118','I','SYIC','25/32',0.0190,NULL,'SKS-25',NULL),(612,'SKS-25','079','118','I','SYIC','13/16',0.0190,NULL,'SKS-25',NULL),(613,'SKS-25','080','118','I','SYIC','27/32',0.0190,NULL,'SKS-25',NULL),(614,'SKS-25','081','118','I','SYIC','7/8',0.0190,NULL,'SKS-25',NULL),(615,'SKS-25','082','118','I','SYIC','29/32',0.0190,NULL,'SKS-25',NULL),(616,'SKS-25','083','118','I','SYIC','15/16',0.0190,NULL,'SKS-25',NULL),(617,'SKS-25','084','118','I','SYIC','31/32',0.0190,NULL,'SKS-25',NULL),(618,'SKS-25','085','118','I','SYIC','1',0.0190,NULL,'SKS-25',NULL),(619,'PNER16','001','119','M','SYIC','3',0.5000,NULL,'PNER16',NULL),(620,'PNER16','002','119','M','SYIC','3.5',0.5000,NULL,'PNER16',NULL),(621,'PNER16','003','119','M','SYIC','4',0.5000,NULL,'PNER16',NULL),(622,'PNER16','004','119','M','SYIC','4.5',0.5000,NULL,'PNER16',NULL),(623,'PNER16','005','119','M','SYIC','5',0.5000,NULL,'PNER16',NULL),(624,'PNER16','006','119','M','SYIC','5.5',0.5000,NULL,'PNER16',NULL),(625,'PNER16','007','119','M','SYIC','6',0.5000,NULL,'PNER16',NULL),(626,'PNER16','008','119','M','SYIC','6.5',0.5000,NULL,'PNER16',NULL),(627,'PNER16','009','119','M','SYIC','7',0.5000,NULL,'PNER16',NULL),(628,'PNER16','010','119','M','SYIC','7.5',0.5000,NULL,'PNER16',NULL),(629,'PNER16','011','119','M','SYIC','8',0.5000,NULL,'PNER16',NULL),(630,'PNER16','012','119','M','SYIC','8.5',0.5000,NULL,'PNER16',NULL),(631,'PNER16','013','119','M','SYIC','9',0.5000,NULL,'PNER16',NULL),(632,'PNER16','014','119','M','SYIC','9.5',0.5000,NULL,'PNER16',NULL),(633,'PNER16','015','119','M','SYIC','10',0.5000,NULL,'PNER16',NULL),(634,'PNER25','001','120','M','SYIC','3',0.5000,NULL,'PNER25',NULL),(635,'PNER25','002','120','M','SYIC','3.5',0.5000,NULL,'PNER25',NULL),(636,'PNER25','003','120','M','SYIC','4',0.5000,NULL,'PNER25',NULL),(637,'PNER25','004','120','M','SYIC','4.5',0.5000,NULL,'PNER25',NULL),(638,'PNER25','005','120','M','SYIC','5',0.5000,NULL,'PNER25',NULL),(639,'PNER25','006','120','M','SYIC','5.5',0.5000,NULL,'PNER25',NULL),(640,'PNER25','007','120','M','SYIC','6',0.5000,NULL,'PNER25',NULL),(641,'PNER25','008','120','M','SYIC','6.5',0.5000,NULL,'PNER25',NULL),(642,'PNER25','009','120','M','SYIC','7',0.5000,NULL,'PNER25',NULL),(643,'PNER25','010','120','M','SYIC','7.5',0.5000,NULL,'PNER25',NULL),(644,'PNER25','011','120','M','SYIC','8',0.5000,NULL,'PNER25',NULL),(645,'PNER25','012','120','M','SYIC','8.5',0.5000,NULL,'PNER25',NULL),(646,'PNER25','013','120','M','SYIC','9',0.5000,NULL,'PNER25',NULL),(647,'PNER25','014','120','M','SYIC','9.5',0.5000,NULL,'PNER25',NULL),(648,'PNER25','015','120','M','SYIC','10',0.5000,NULL,'PNER25',NULL),(649,'PNER25','016','120','M','SYIC','10.5',0.5000,NULL,'PNER25',NULL),(650,'PNER25','017','120','M','SYIC','11',0.5000,NULL,'PNER25',NULL),(651,'PNER25','018','120','M','SYIC','11.5',0.5000,NULL,'PNER25',NULL),(652,'PNER25','019','120','M','SYIC','12',0.5000,NULL,'PNER25',NULL),(653,'PNER25','020','120','M','SYIC','12.5',0.5000,NULL,'PNER25',NULL),(654,'PNER25','021','120','M','SYIC','13',0.5000,NULL,'PNER25',NULL),(655,'PNER25','022','120','M','SYIC','13.5',0.5000,NULL,'PNER25',NULL),(656,'PNER25','023','120','M','SYIC','14',0.5000,NULL,'PNER25',NULL),(657,'PNER25','024','120','M','SYIC','14.5',0.5000,NULL,'PNER25',NULL),(658,'PNER25','025','120','M','SYIC','15',0.5000,NULL,'PNER25',NULL),(659,'PNER25','026','120','M','SYIC','15.5',0.5000,NULL,'PNER25',NULL),(660,'PNER25','027','120','M','SYIC','16',0.5000,NULL,'PNER25',NULL),(661,'MILL CHUCK - (ID 20mm)','001','121','M','GENERIC','6',0.0000,NULL,'G',NULL),(662,'MILL CHUCK - (ID 20mm)','002','121','M','GENERIC','8',0.0000,NULL,'G',NULL),(663,'MILL CHUCK - (ID 20mm)','003','121','M','GENERIC','10',0.0000,NULL,'G',NULL),(664,'MILL CHUCK - (ID 20mm)','004','121','M','GENERIC','12',0.0000,NULL,'G',NULL),(665,'MILL CHUCK - (ID 20mm)','005','121','M','GENERIC','16',0.0000,NULL,'G',NULL),(666,'MILL CHUCK - (ID 20mm)','006','121','I','GENERIC','1/8',0.0000,NULL,'G',NULL),(667,'MILL CHUCK - (ID 20mm)','007','121','I','GENERIC','3/16',0.0000,NULL,'G',NULL),(668,'MILL CHUCK - (ID 20mm)','008','121','I','GENERIC','1/4',0.0000,NULL,'G',NULL),(669,'MILL CHUCK - (ID 20mm)','009','121','I','GENERIC','5/16',0.0000,NULL,'G',NULL),(670,'MILL CHUCK - (ID 20mm)','010','121','I','GENERIC','3/8',0.0000,NULL,'G',NULL),(671,'MILL CHUCK - (ID 20mm)','011','121','I','GENERIC','7/16',0.0000,NULL,'G',NULL),(672,'MILL CHUCK - (ID 20mm)','012','121','I','GENERIC','1/2',0.0000,NULL,'G',NULL),(673,'MILL CHUCK - (ID 20mm)','013','121','I','GENERIC','9/16',0.0000,NULL,'G',NULL),(674,'MILL CHUCK - (ID 20mm)','014','121','I','GENERIC','5/8',0.0000,NULL,'G',NULL),(675,'MILL CHUCK - (ID 32mm)','001','122','M','GENERIC','6',0.0000,NULL,'G',NULL),(676,'MILL CHUCK - (ID 32mm)','002','122','M','GENERIC','8',0.0000,NULL,'G',NULL),(677,'MILL CHUCK - (ID 32mm)','003','122','M','GENERIC','10',0.0000,NULL,'G',NULL),(678,'MILL CHUCK - (ID 32mm)','004','122','M','GENERIC','12',0.0000,NULL,'G',NULL),(679,'MILL CHUCK - (ID 32mm)','005','122','M','GENERIC','16',0.0000,NULL,'G',NULL),(680,'MILL CHUCK - (ID 32mm)','006','122','M','GENERIC','20',0.0000,NULL,'G',NULL),(681,'MILL CHUCK - (ID 32mm)','007','122','M','GENERIC','25',0.0000,NULL,'G',NULL),(682,'MILL CHUCK - (ID 32mm)','008','122','I','GENERIC','1/8',0.0000,NULL,'G',NULL),(683,'MILL CHUCK - (ID 32mm)','009','122','I','GENERIC','3/16',0.0000,NULL,'G',NULL),(684,'MILL CHUCK - (ID 32mm)','010','122','I','GENERIC','1/4',0.0000,NULL,'G',NULL),(685,'MILL CHUCK - (ID 32mm)','011','122','I','GENERIC','5/16',0.0000,NULL,'G',NULL),(686,'MILL CHUCK - (ID 32mm)','012','122','I','GENERIC','3/8',0.0000,NULL,'G',NULL),(687,'MILL CHUCK - (ID 32mm)','013','122','I','GENERIC','7/16',0.0000,NULL,'G',NULL),(688,'MILL CHUCK - (ID 32mm)','014','122','I','GENERIC','1/2',0.0000,NULL,'G',NULL),(689,'MILL CHUCK - (ID 32mm)','015','122','I','GENERIC','9/16',0.0000,NULL,'G',NULL),(690,'MILL CHUCK - (ID 32mm)','016','122','I','GENERIC','5/8',0.0000,NULL,'G',NULL),(691,'MILL CHUCK - (ID 32mm)','017','122','I','GENERIC','3/4',0.0000,NULL,'G',NULL),(692,'MILL CHUCK - (ID 32mm)','018','122','I','GENERIC','7/8',0.0000,NULL,'G',NULL),(693,'MILL CHUCK - (ID 32mm)','019','122','I','GENERIC','1',0.0000,NULL,'G',NULL),(694,'SLC6','001','127','M','SYIC','3',0.0000,NULL,'SLC6',NULL),(695,'SLC6','002','127','M','SYIC','4',0.0000,NULL,'SLC6',NULL),(696,'SLC6','003','127','M','SYIC','5',0.0000,NULL,'SLC6',NULL),(697,'SLC6','004','127','M','SYIC','6',0.0000,NULL,'SLC6',NULL),(698,'PNOZ25','001','132','M','SYIC','1',0.5000,NULL,'G',NULL),(699,'PNOZ25','002','132','M','SYIC','1.5',0.5000,NULL,'PNOZ25',NULL),(700,'PNOZ25','003','132','M','SYIC','2',0.5000,NULL,'PNOZ25',NULL),(701,'PNOZ25','004','132','M','SYIC','2.5',0.5000,NULL,'PNOZ25',NULL),(702,'PNOZ25','005','132','M','SYIC','3',0.5000,NULL,'PNOZ25',NULL),(703,'PNOZ25','006','132','M','SYIC','3.5',0.5000,NULL,'PNOZ25',NULL),(704,'PNOZ25','007','132','M','SYIC','4',0.5000,NULL,'PNOZ25',NULL),(705,'PNOZ25','008','132','M','SYIC','4.5',0.5000,NULL,'PNOZ25',NULL),(706,'PNOZ25','009','132','M','SYIC','5',0.5000,NULL,'PNOZ25',NULL),(707,'PNOZ25','010','132','M','SYIC','5.5',0.5000,NULL,'PNOZ25',NULL),(708,'PNOZ25','011','132','M','SYIC','6',0.5000,NULL,'PNOZ25',NULL),(709,'PNOZ25','012','132','M','SYIC','6.5',0.5000,NULL,'PNOZ25',NULL),(710,'PNOZ25','013','132','M','SYIC','7',0.5000,NULL,'PNOZ25',NULL),(711,'PNOZ25','014','132','M','SYIC','7.5',0.5000,NULL,'PNOZ25',NULL),(712,'PNOZ25','015','132','M','SYIC','8',0.5000,NULL,'PNOZ25',NULL),(713,'PNOZ25','016','132','M','SYIC','8.5',0.5000,NULL,'PNOZ25',NULL),(714,'PNOZ25','017','132','M','SYIC','9',0.5000,NULL,'PNOZ25',NULL),(715,'PNOZ25','018','132','M','SYIC','9.5',0.5000,NULL,'PNOZ25',NULL),(716,'PNOZ25','019','132','M','SYIC','10',0.5000,NULL,'PNOZ25',NULL),(717,'PNOZ25','020','132','M','SYIC','10.5',0.5000,NULL,'PNOZ25',NULL),(718,'PNOZ25','021','132','M','SYIC','11',0.5000,NULL,'PNOZ25',NULL),(719,'PNOZ25','022','132','M','SYIC','11.5',0.5000,NULL,'PNOZ25',NULL),(720,'PNOZ25','023','132','M','SYIC','12',0.5000,NULL,'PNOZ25',NULL),(721,'PNOZ25','024','132','M','SYIC','12.5',0.5000,NULL,'PNOZ25',NULL),(722,'PNOZ25','025','132','M','SYIC','13',0.5000,NULL,'PNOZ25',NULL),(723,'PNOZ25','026','132','M','SYIC','13.5',0.5000,NULL,'PNOZ25',NULL),(724,'PNOZ25','027','132','M','SYIC','14',0.5000,NULL,'PNOZ25',NULL),(725,'PNOZ25','028','132','M','SYIC','14.5',0.5000,NULL,'PNOZ25',NULL),(726,'PNOZ25','029','132','M','SYIC','15',0.5000,NULL,'PNOZ25',NULL),(727,'PNOZ25','030','132','M','SYIC','15.5',0.5000,NULL,'PNOZ25',NULL),(728,'PNOZ25','031','132','M','SYIC','16',0.5000,NULL,'PNOZ25',NULL),(729,'PNOZ25','032','132','M','SYIC','16.5',0.5000,NULL,'PNOZ25',NULL),(730,'PNOZ25','033','132','M','SYIC','17',0.5000,NULL,'PNOZ25',NULL),(731,'PNOZ25','034','132','M','SYIC','17.5',0.5000,NULL,'PNOZ25',NULL),(732,'PNOZ25','035','132','M','SYIC','18',0.5000,NULL,'PNOZ25',NULL),(733,'PNOZ25','036','132','M','SYIC','18.5',0.5000,NULL,'PNOZ25',NULL),(734,'PNOZ25','037','132','M','SYIC','19',0.5000,NULL,'PNOZ25',NULL),(735,'PNOZ25','038','132','M','SYIC','19.5',0.5000,NULL,'PNOZ25',NULL),(736,'PNOZ25','039','132','M','SYIC','20',0.5000,NULL,'PNOZ25',NULL),(737,'PNOZ25','040','132','M','SYIC','20.5',0.5000,NULL,'PNOZ25',NULL),(738,'PNOZ25','041','132','M','SYIC','21',0.5000,NULL,'PNOZ25',NULL),(739,'PNOZ25','042','132','I','SYIC','3/64',0.0190,NULL,'PNOZ25',NULL),(740,'PNOZ25','043','132','I','SYIC','1/16',0.0190,NULL,'PNOZ25',NULL),(741,'PNOZ25','044','132','I','SYIC','3/32',0.0190,NULL,'PNOZ25',NULL),(742,'PNOZ25','045','132','I','SYIC','7/64',0.0190,NULL,'PNOZ25',NULL),(743,'PNOZ25','046','132','I','SYIC','1/8',0.0190,NULL,'PNOZ25',NULL),(744,'PNOZ25','047','132','I','SYIC','9/64',0.0190,NULL,'PNOZ25',NULL),(745,'PNOZ25','048','132','I','SYIC','5/32',0.0190,NULL,'PNOZ25',NULL),(746,'PNOZ25','049','132','I','SYIC','11/64',0.0190,NULL,'PNOZ25',NULL),(747,'PNOZ25','050','132','I','SYIC','3/16',0.0190,NULL,'PNOZ25',NULL),(748,'PNOZ25','051','132','I','SYIC','13/64',0.0190,NULL,'PNOZ25',NULL),(749,'PNOZ25','052','132','I','SYIC','7/32',0.0190,NULL,'PNOZ25',NULL),(750,'PNOZ25','053','132','I','SYIC','1/4',0.0190,NULL,'PNOZ25',NULL),(751,'PNOZ25','054','132','I','SYIC','17/64',0.0190,NULL,'PNOZ25',NULL),(752,'PNOZ25','055','132','I','SYIC','9/32',0.0190,NULL,'PNOZ25',NULL),(753,'PNOZ25','056','132','I','SYIC','19/64',0.0190,NULL,'PNOZ25',NULL),(754,'PNOZ25','057','132','I','SYIC','5/16',0.0190,NULL,'PNOZ25',NULL),(755,'PNOZ25','058','132','I','SYIC','21/64',0.0190,NULL,'PNOZ25',NULL),(756,'PNOZ25','059','132','I','SYIC','11/32',0.0190,NULL,'PNOZ25',NULL),(757,'PNOZ25','060','132','I','SYIC','23/64',0.0190,NULL,'PNOZ25',NULL),(758,'PNOZ25','061','132','I','SYIC','3/8',0.0190,NULL,'PNOZ25',NULL),(759,'PNOZ25','062','132','I','SYIC','13/32',0.0190,NULL,'PNOZ25',NULL),(760,'PNOZ25','063','132','I','SYIC','27/64',0.0190,NULL,'PNOZ25',NULL),(761,'PNOZ25','064','132','I','SYIC','7/16',0.0190,NULL,'PNOZ25',NULL),(762,'PNOZ25','065','132','I','SYIC','29/64',0.0190,NULL,'PNOZ25',NULL),(763,'PNOZ25','066','132','I','SYIC','15/32',0.0190,NULL,'PNOZ25',NULL),(764,'PNOZ25','067','132','I','SYIC','31/64',0.0190,NULL,'PNOZ25',NULL),(765,'PNOZ25','068','132','I','SYIC','1/2',0.0190,NULL,'PNOZ25',NULL),(766,'PNOZ25','069','132','I','SYIC','9/16',0.0190,NULL,'PNOZ25',NULL),(767,'PNOZ25','070','132','I','SYIC','37/64',0.0190,NULL,'PNOZ25',NULL),(768,'PNOZ25','071','132','I','SYIC','19/32',0.0190,NULL,'PNOZ25',NULL),(769,'PNOZ25','072','132','I','SYIC','39/64',0.0190,NULL,'PNOZ25',NULL),(770,'PNOZ25','073','132','I','SYIC','5/8',0.0190,NULL,'PNOZ25',NULL),(771,'PNOZ25','074','132','I','SYIC','41/64',0.0190,NULL,'PNOZ25',NULL),(772,'PNOZ25','075','132','I','SYIC','21/32',0.0190,NULL,'PNOZ25',NULL),(773,'PNOZ25','076','132','I','SYIC','43/64',0.0190,NULL,'PNOZ25',NULL),(774,'PNOZ25','077','132','I','SYIC','11/16',0.0190,NULL,'PNOZ25',NULL),(775,'PNOZ25','078','132','I','SYIC','23/32',0.0190,NULL,'PNOZ25',NULL),(776,'PNOZ25','079','132','I','SYIC','47/64',0.0190,NULL,'PNOZ25',NULL),(777,'PNOZ25','080','132','I','SYIC','3/4',0.0190,NULL,'PNOZ25',NULL),(778,'PNOZ25','081','132','I','SYIC','25/32',0.0190,NULL,'PNOZ25',NULL),(779,'PNOZ25','082','132','I','SYIC','7/8',0.0190,NULL,'PNOZ25',NULL);
/*!40000 ALTER TABLE `settings_tool_holder_collet` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_holder_master`
--

DROP TABLE IF EXISTS `settings_tool_holder_master`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_holder_master` (
  `Type_SNo` int(11) NOT NULL,
  `Holder_Type` varchar(60) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  `Make` varchar(20) DEFAULT NULL,
  `Max_Dia_Metric` varchar(10) DEFAULT NULL,
  `Max_Dia_Inch` varchar(10) DEFAULT NULL,
  `Min_Dia_Range` varchar(10) DEFAULT NULL,
  `Nose_Dia` decimal(12,2) DEFAULT NULL,
  `Collet_Usage` varchar(1) DEFAULT NULL,
  `Collet_Code` varchar(20) DEFAULT NULL,
  `Collet_UID` varchar(3) DEFAULT NULL,
  PRIMARY KEY (`Type_SNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_holder_master`
--

LOCK TABLES `settings_tool_holder_master` WRITE;
/*!40000 ALTER TABLE `settings_tool_holder_master` DISABLE KEYS */;
INSERT INTO `settings_tool_holder_master` VALUES (101,'ER8 Collet Chuck - Integral','Y','GENERIC','5','0.187',NULL,NULL,'Y','G','101'),(102,'ER8 Collet Chuck - Straight Shank','Y','GENERIC','5','0.187',NULL,NULL,'Y','G','101'),(103,'ER11 Collet Chuck - Integral','Y','GENERIC','7','0.25',NULL,NULL,'Y','G','103'),(104,'ER11 Collet Chuck - Straight Shank','Y','GENERIC','7','0.25',NULL,NULL,'Y','G','103'),(105,'ER16 Collet Chuck - Integral','Y','GENERIC','10','0.406',NULL,NULL,'Y','G','105'),(106,'ER16 Collet Chuck - Straight Shank','Y','GENERIC','10','0.406',NULL,NULL,'Y','G','105'),(107,'ER20 Collet Chuck - Integral','Y','GENERIC','13','0.5',NULL,NULL,'Y','G','107'),(108,'ER20 Collet Chuck - Straight Shank','Y','GENERIC','13','0.5',NULL,NULL,'Y','G','107'),(109,'ER25 Collet Chuck - Integral','Y','GENERIC','16','0.625',NULL,NULL,'Y','G','109'),(110,'ER25 Collet Chuck - Straight Shank','Y','GENERIC','16','0.625',NULL,NULL,'Y','G','109'),(111,'ER32 Collet Chuck - Integral','Y','GENERIC','20','.750',NULL,NULL,'Y','G','111'),(112,'ER40 Collet Chuck - Integral','Y','GENERIC','26','1',NULL,NULL,'Y','G','112'),(113,'ER50 Collet Chuck - Integral','N','GENERIC','34','1.25',NULL,NULL,'Y','G','113'),(114,'SKS6 Precision Collet Chuck - Integral','Y','SYIC','6',NULL,NULL,18.00,'Y','SKS6','114'),(115,'SKS10 Precision Collet Chuck - Integral','N','SYIC','10',NULL,NULL,30.00,'Y','SKS10','115'),(116,'SKS16 Precision Collet Chuck - Integral','Y','SYIC','16',NULL,NULL,40.00,'Y','SKS16','116'),(117,'SKS25 Precision Collet Chuck - Integral','Y','SYIC','25',NULL,NULL,55.10,'Y','SKS25','117'),(118,'SD16 Precision Collet Chuck - Integral','N','Millstar','16',NULL,NULL,40.00,'Y','SD-16','118'),(119,'PNER-16 Collet Chuck - Integral','Y','SYIC','10',NULL,NULL,30.00,'Y','PNER16','119'),(120,'PNER-25 Collet Chuck - Integral','Y','SYIC','16',NULL,NULL,40.00,'Y','PNER25','120'),(121,'Mill Chuck (ID 20mm) - Integral','N','GENERIC','20','.625',NULL,55.00,'Y','G','121'),(122,'Mill Chuck (ID 32mm) - Integral','Y','GENERIC','32','1.25',NULL,73.00,'Y','G','122'),(123,'Hydraulic Chuck - Integral','N','GENERIC',NULL,NULL,NULL,NULL,'Y','G','123'),(124,'Shrink Fit Chuck - Integral','Y','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(125,'Shrink Fit Chuck - Modular','N','GENERIC',NULL,NULL,NULL,NULL,'Y','G','125'),(126,'Face Mill Arbor','Y','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(127,'SBL6 - Collet Type Extension Sleeve Holder','Y','SYIC','6',NULL,NULL,NULL,'Y','SLC-6','127'),(128,'SL - Straight Extension Side Lock Holder','Y','SYIC',NULL,NULL,NULL,NULL,'N',NULL,'128'),(129,'Drill Chuck - Integral','Y','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(130,'Drill Chuck - Modular','Y','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(131,'Side Lock Holder','N','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(132,'Angle Head Holder - Integral','Y','GENERIC',NULL,NULL,NULL,NULL,'N',NULL,NULL),(133,'PNOZ-25 Collet Chuck - Integral','Y','SYIC','25','1',NULL,NULL,'Y','PNOZ25','133');
/*!40000 ALTER TABLE `settings_tool_holder_master` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_holder_taper_type`
--

DROP TABLE IF EXISTS `settings_tool_holder_taper_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_holder_taper_type` (
  `id` int(5) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_holder_taper_type`
--

LOCK TABLES `settings_tool_holder_taper_type` WRITE;
/*!40000 ALTER TABLE `settings_tool_holder_taper_type` DISABLE KEYS */;
INSERT INTO `settings_tool_holder_taper_type` VALUES (1,'BT - 40','Y'),(2,'BBT - 40','Y'),(3,'BT - 50','N'),(4,'BBT - 50','N'),(5,'HSK - 50A','N'),(6,'HSK - 63A','N'),(7,'HSK - 100A','N'),(8,'CAT - 40','N'),(9,'CAT - 50','N'),(10,'SK - 40','N'),(11,'SK - 50','N');
/*!40000 ALTER TABLE `settings_tool_holder_taper_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_material`
--

DROP TABLE IF EXISTS `settings_tool_material`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_material` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Material` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_material`
--

LOCK TABLES `settings_tool_material` WRITE;
/*!40000 ALTER TABLE `settings_tool_material` DISABLE KEYS */;
INSERT INTO `settings_tool_material` VALUES (1,'Carbide'),(2,'HSS'),(3,'Brazed Carbide'),(4,'CBN');
/*!40000 ALTER TABLE `settings_tool_material` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_neck_type`
--

DROP TABLE IF EXISTS `settings_tool_neck_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_neck_type` (
  `id` int(2) NOT NULL AUTO_INCREMENT,
  `Type` varchar(25) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_neck_type`
--

LOCK TABLES `settings_tool_neck_type` WRITE;
/*!40000 ALTER TABLE `settings_tool_neck_type` DISABLE KEYS */;
INSERT INTO `settings_tool_neck_type` VALUES (1,'Relieved Neck'),(2,'Taper Neck'),(3,'No Neck'),(4,'Larger than Cutting Ø');
/*!40000 ALTER TABLE `settings_tool_neck_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tool_variables`
--

DROP TABLE IF EXISTS `settings_tool_variables`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tool_variables` (
  `SNo` int(11) NOT NULL AUTO_INCREMENT,
  `Angle_Head_Tool_Type_35` varchar(45) DEFAULT NULL,
  `AHT_Type_SNo` int(3) DEFAULT NULL,
  `3` varchar(1) DEFAULT NULL,
  `Indexable_Insert_Type_33` varchar(45) DEFAULT NULL,
  `5` varchar(1) DEFAULT NULL,
  `Non_Indexable_Insert_Type_34` varchar(50) DEFAULT NULL,
  `7` varchar(1) DEFAULT NULL,
  `Tool_Shank_Material` varchar(45) DEFAULT NULL,
  `9` varchar(1) DEFAULT NULL,
  `Insert_Tool_Shank_Type_28` varchar(50) DEFAULT NULL,
  `11` varchar(1) DEFAULT NULL,
  `Integral_Shank_Type_29_31` varchar(50) DEFAULT NULL,
  `Integral_Shank_Permission` varchar(1) DEFAULT NULL,
  `14` varchar(1) DEFAULT NULL,
  `ShellMill_Type_27` varchar(50) DEFAULT NULL,
  `16` varchar(1) DEFAULT NULL,
  `Turning_Tool_Type_32` varchar(50) DEFAULT NULL,
  `Turning_Tool_Permission` varchar(1) DEFAULT NULL,
  `19` varchar(1) DEFAULT NULL,
  `Tool_Coating` varchar(20) DEFAULT NULL,
  `21` varchar(1) DEFAULT NULL,
  `Tool_Material` varchar(45) DEFAULT NULL,
  `23` varchar(1) DEFAULT NULL,
  `Tool_Neck_Type` varchar(45) DEFAULT NULL,
  `25` varchar(1) DEFAULT NULL,
  `T_Slot_Radius_Side` varchar(20) DEFAULT NULL,
  `27` varchar(1) DEFAULT NULL,
  `Material_Geometry` varchar(100) DEFAULT NULL,
  `Life_Factor` decimal(12,2) DEFAULT NULL,
  `30` varchar(1) DEFAULT NULL,
  `Collet_Type_HC` varchar(45) DEFAULT NULL COMMENT 'VARIOUS TYPES OF COLLETS\nREGULAR\nTHROUGH COLLET COOLANT\nSEALED COLLET\nSS COLLET',
  `32` varchar(1) DEFAULT NULL,
  `Collet_Nut_Type_HN` varchar(45) DEFAULT NULL COMMENT 'COLLET NUT TYPES',
  `34` varchar(1) DEFAULT NULL,
  `Angular_Head_Holding_Type` varchar(10) DEFAULT NULL,
  `Angular_Head_Max_Dia_M` varchar(10) DEFAULT NULL,
  `Angular_Head_Max_Dia_I` varchar(10) DEFAULT NULL,
  PRIMARY KEY (`SNo`),
  KEY `AHT_Type_SNo_index` (`AHT_Type_SNo`),
  KEY `3_index` (`3`),
  KEY `5_index` (`5`),
  KEY `7_index` (`7`),
  KEY `9_index` (`9`),
  KEY `11_index` (`11`),
  KEY `14_index` (`14`),
  KEY `16_index` (`16`),
  KEY `19_index` (`19`),
  KEY `21_index` (`21`),
  KEY `23_index` (`23`),
  KEY `25_index` (`25`),
  KEY `27_index` (`27`)
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8 COMMENT='TOOL RELATED SETTINGS DATA';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tool_variables`
--

LOCK TABLES `settings_tool_variables` WRITE;
/*!40000 ALTER TABLE `settings_tool_variables` DISABLE KEYS */;
INSERT INTO `settings_tool_variables` VALUES (1,'Drill',14,NULL,'Facemill Insert',NULL,'Ballnose Insert',NULL,'Steel',NULL,'Square Shoulder Type Shank',NULL,'Cylindrical Type','Y',NULL,'Facemill Cutter',NULL,'External ISO Turning Tool','Y',NULL,'UNCOATED',NULL,'Carbide',NULL,'Relieved Neck',NULL,'BOTTOM',NULL,'Aluminium (Aerospace Grade)',1.00,NULL,'REGULAR',NULL,'REGULAR NUT',NULL,'ER8','5','0.187'),(2,'Step Drill',15,NULL,'Square Shoulder Insert',NULL,'Corner Radius Endmill Insert',NULL,'Carbide',NULL,'Back Taper Type Shank',NULL,'Integral BT-30 Type','Y',NULL,'Back Taper Cutter',NULL,'External Grooving and Parting Tool','Y',NULL,'TLN',NULL,'HSS',NULL,'Taper Neck',NULL,'TOP',NULL,'Aluminium (Commercial Grade)',1.50,NULL,'TAP COLLET',NULL,'SEALED NUT',NULL,'ER11','7','0.25'),(3,'Reamer',16,NULL,'High Feed Insert',NULL,'High Feed Insert',NULL,'Aluminium',NULL,'High Feed Insert Shank',NULL,'Integral BBT-30 Type','Y',NULL,'Square Shoulder Cutter',NULL,'External Thread Turning Tool','Y',NULL,'TiN',NULL,'Brazed Carbide',NULL,'No Neck',NULL,'BOTTOM & TOP',NULL,'P20 / H13 (Less than 44 HRC)',0.40,NULL,'THROUGH COLLET COOLANT',NULL,'HIGHSPEED NUT',NULL,'ER16','10','0.406'),(4,'Ballnose Endmill',12,NULL,'Round Insert',NULL,'Back Draft Insert',NULL,'Anti Vibration Type',NULL,'Round Insert Shank',NULL,'Integral BT-40 Type','Y',NULL,'Round Insert Cutter',NULL,'External Special Turning Tool','Y',NULL,'HSN',NULL,'CBN',NULL,'Larger than Cutting Ø',NULL,'NO RADIUS',NULL,'H11 / H13 (44 to 55 HRC)',0.35,NULL,'SEALED COLLET',NULL,NULL,NULL,'ER20','13','0.5'),(5,'Corner Radius Endmill',13,NULL,'Corner Radius Type Insert',NULL,'Back Draft + Straight Land Insert (BDS)',NULL,NULL,NULL,'Ballnose Insert Shank',NULL,'Integral BBT 40 Type','Y',NULL,'High Feed Cutter',NULL,'Internal ISO Turning Tool','Y',NULL,'MX',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'H11 / H13 (56 to 60 HRC)',0.30,NULL,'SS COLLET',NULL,NULL,NULL,'ER25','16','0.625'),(6,'Flat Endmill',11,NULL,'Boring Insert',NULL,'Toroid Insert',NULL,NULL,NULL,'Corner Radius Endmill Shank',NULL,'Integral BT-50 Type','N',NULL,'Drilling Cutter',NULL,'Internal Grooving and Parting Tool','Y',NULL,'DMD',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Stainless Steel (400 Series)',0.50,NULL,NULL,NULL,NULL,NULL,'ER32','20','0.75'),(7,'Holemill',17,NULL,'Thread Mill Insert',NULL,'Drill Insert',NULL,NULL,NULL,'Thread Mill Shank',NULL,'Integral BBT-50 Type','N',NULL,'U-Drill Cutter',NULL,'Internal Thread Turning Tool','Y',NULL,'DLC',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Stainless Steel (300 Series / PH Steels)',0.30,NULL,NULL,NULL,NULL,NULL,'ER40','26','1.0'),(8,NULL,NULL,NULL,'Drill Insert',NULL,'Step Drill Insert',NULL,NULL,NULL,'Drilling Shank',NULL,'Integral HSK-50A Type','N',NULL,'T-Slot Cutter',NULL,'Internal Special Turning Tool','Y',NULL,'PCD',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Ti6Al4V (Bar Stock)',0.35,NULL,NULL,NULL,NULL,NULL,'ER50','34','1.25'),(9,NULL,NULL,NULL,'U-Drill Insert',NULL,'Reamer Insert',NULL,NULL,NULL,'U-Drill Shank',NULL,'Integral HSK-63A Type','N',NULL,'Special Insert Cutter',NULL,'Internal Drilling Tool','Y',NULL,'AlTiN',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Ti6Al4V (Forged)',0.25,NULL,NULL,NULL,NULL,NULL,'SKS16','16',NULL),(10,NULL,NULL,NULL,'Reamer Insert',NULL,'Boring Insert',NULL,NULL,NULL,'T-Slot Shank',NULL,'Integral HSK-100A Type','N',NULL,'ISO Milling Insert Cutter',NULL,'Round Insert Turning Tool','Y',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Inconel / Cobalt Chrome',0.15,NULL,NULL,NULL,NULL,NULL,'SKS25','25',NULL),(11,NULL,NULL,NULL,'ISO Milling',NULL,NULL,NULL,NULL,NULL,'ISO Milling Insert Shank',NULL,'Integral CAT-40 Type','N',NULL,NULL,NULL,'U-Drill Insert Turning Tool','Y',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Plastic',1.50,NULL,NULL,NULL,NULL,NULL,'PNOZ25','25',NULL),(12,NULL,NULL,NULL,'ISO Turning',NULL,NULL,NULL,NULL,NULL,'Reamer Shank',NULL,'Integral CAT-50 Type','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,' Common',1.00,NULL,NULL,NULL,NULL,NULL,'BT30',NULL,NULL),(13,NULL,NULL,NULL,'Turning - Threading',NULL,NULL,NULL,NULL,NULL,'Special Insert Shank',NULL,'Integral SK-40 Type','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BT40',NULL,NULL),(14,NULL,NULL,NULL,'Turning - Grooving',NULL,NULL,NULL,NULL,NULL,NULL,NULL,'Integral SK-50 Type','N',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'BT50',NULL,NULL),(15,NULL,NULL,NULL,'Turning - Parting',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'SK40',NULL,NULL),(16,NULL,NULL,NULL,'Special Insert',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'SK50',NULL,NULL),(17,NULL,NULL,NULL,'T-Slot Insert',NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'HSK-63A',NULL,NULL),(18,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,'HSK-100A',NULL,NULL);
/*!40000 ALTER TABLE `settings_tool_variables` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tools_type`
--

DROP TABLE IF EXISTS `settings_tools_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tools_type` (
  `Type_SNo` int(2) NOT NULL AUTO_INCREMENT,
  `Type` varchar(40) DEFAULT NULL,
  `Code` varchar(10) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  `Category_Code` varchar(3) DEFAULT NULL,
  PRIMARY KEY (`Type_SNo`)
) ENGINE=InnoDB AUTO_INCREMENT=40 DEFAULT CHARSET=utf8 COMMENT='TOOL TYPES FOR MAIN ITEM SELECTION WITH UID FOR EACH TYPE, ALPHA CODE FOR EACH TYPE AND PERMISSION FOR ADDITION INTO DROP DOWN';
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tools_type`
--

LOCK TABLES `settings_tools_type` WRITE;
/*!40000 ALTER TABLE `settings_tools_type` DISABLE KEYS */;
INSERT INTO `settings_tools_type` VALUES (11,'Flat Endmill','EM','Y','S'),(12,'Ballnose Endmill','BM','Y','S'),(13,'Corner Radius Endmill','BU','Y','S'),(14,'Drill','DR','Y','S'),(15,'Step Drill','SD','Y','S'),(16,'Reamer','RE','Y','S'),(17,'Holemill','HM','Y','S'),(18,'Thread Mill','TM','Y','S'),(19,'Machine Tap','MT','Y','S'),(20,'Hand Tap','HT','Y','S'),(21,'Chamfer Tool','CT','Y','S'),(22,'T-Slot Tool','TC','Y','S'),(23,'Lollypop Tool','LT','Y','S'),(24,'Dovetail Tool','DT','Y','S'),(25,'Form Tool','FR','Y','S'),(26,'Burnishing Tool','BT','Y','S'),(27,'Insert Type Shell Mill','IS','Y','I'),(28,'Insert Type Shank Mill','IT','Y','I'),(29,'Boring Head for Milling','BH','Y','I'),(30,'Boring Bar for Milling','BB','Y','I'),(31,'Boring Tool for Milling (Integral)','BT','Y','I'),(32,'Turning Tool Holders','TT','Y','I'),(33,'Indexable Inserts','II','Y','I'),(34,'Non Indexable Inserts','NI','Y','I'),(35,'Angle Head Tools','AT','Y','S'),(36,'Spare Screws for Insert Type Tools','SS','Y','IS'),(37,'Spare Keys for Insert Type Tools','SK','Y','IS'),(38,'Spares for Insert Type Tools','ST','Y','IS'),(39,'Hand Die - Threading','HD','Y','S');
/*!40000 ALTER TABLE `settings_tools_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_tslot_radius_sides`
--

DROP TABLE IF EXISTS `settings_tslot_radius_sides`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_tslot_radius_sides` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Sides` varchar(40) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_tslot_radius_sides`
--

LOCK TABLES `settings_tslot_radius_sides` WRITE;
/*!40000 ALTER TABLE `settings_tslot_radius_sides` DISABLE KEYS */;
INSERT INTO `settings_tslot_radius_sides` VALUES (1,'BOTTOM'),(2,'TOP'),(3,'BOTTOM & TOP'),(4,'NONE');
/*!40000 ALTER TABLE `settings_tslot_radius_sides` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_turning_tool_type`
--

DROP TABLE IF EXISTS `settings_turning_tool_type`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_turning_tool_type` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `Type` varchar(45) DEFAULT NULL,
  `Permission` varchar(1) DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_turning_tool_type`
--

LOCK TABLES `settings_turning_tool_type` WRITE;
/*!40000 ALTER TABLE `settings_turning_tool_type` DISABLE KEYS */;
INSERT INTO `settings_turning_tool_type` VALUES (1,'External ISO Turning Tool','Y'),(2,'External Grooving and Parting Tool','Y'),(3,'External Thread Turning Tool','Y'),(4,'External Special Turning Tool','Y'),(5,'Internal ISO Turning Tool','Y'),(6,'Internal Grooving and Parting Tool','Y'),(7,'Internal Thread Turning Tool','Y'),(8,'Internal Special Turning Tool','Y'),(9,'Internal Drilling Tool','Y'),(10,'Round Insert Turning Tool','Y'),(11,'U-Drill Insert Turning Tool','Y');
/*!40000 ALTER TABLE `settings_turning_tool_type` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_units`
--

DROP TABLE IF EXISTS `settings_units`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_units` (
  `eid` int(10) NOT NULL AUTO_INCREMENT,
  `Units` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_units`
--

LOCK TABLES `settings_units` WRITE;
/*!40000 ALTER TABLE `settings_units` DISABLE KEYS */;
INSERT INTO `settings_units` VALUES (1,'Metric'),(2,'Inch');
/*!40000 ALTER TABLE `settings_units` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_uom`
--

DROP TABLE IF EXISTS `settings_uom`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_uom` (
  `eid` int(10) NOT NULL AUTO_INCREMENT,
  `UOM` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_uom`
--

LOCK TABLES `settings_uom` WRITE;
/*!40000 ALTER TABLE `settings_uom` DISABLE KEYS */;
INSERT INTO `settings_uom` VALUES (1,'No.s'),(2,'Set');
/*!40000 ALTER TABLE `settings_uom` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `settings_yes_no`
--

DROP TABLE IF EXISTS `settings_yes_no`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `settings_yes_no` (
  `eid` int(11) NOT NULL AUTO_INCREMENT,
  `Choice` varchar(5) DEFAULT NULL,
  PRIMARY KEY (`eid`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `settings_yes_no`
--

LOCK TABLES `settings_yes_no` WRITE;
/*!40000 ALTER TABLE `settings_yes_no` DISABLE KEYS */;
INSERT INTO `settings_yes_no` VALUES (1,'Yes'),(2,'No');
/*!40000 ALTER TABLE `settings_yes_no` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'ft_tools_inv'
--

--
-- Dumping routines for database 'ft_tools_inv'
--
/*!50003 DROP PROCEDURE IF EXISTS `Create_tools_master` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8 */ ;
/*!50003 SET character_set_results = utf8 */ ;
/*!50003 SET collation_connection  = utf8_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'STRICT_TRANS_TABLES,NO_AUTO_CREATE_USER,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Create_tools_master`(IN in_type_sno INT(4) ,
                                         IN in_tool_code CHAR(30),
                                         IN in_Category CHAR(30),
                                         IN in_uom         CHAR(30),
                                         IN in_tool_type   CHAR(45), -- 5
										 IN in_Mfg_Code    CHAR(45), 
										 IN in_Cutting_Dia CHAR(30), -- DOUBLE
                                         IN in_CorRad      CHAR(30),
										 IN in_Shank_Dia    CHAR(30), -- DOUBLE
                                         IN in_NoOf_Flutes CHAR(30), -- 10  -- INT(10)
                                         IN in_Flute_Len   CHAR(30), -- DOUBLE
                                         IN in_Neck_Type   CHAR(30),
                                         IN in_Neck_Len    CHAR(30), -- INT(10)
                                         IN in_Neck_Dia    CHAR(30), -- INT(10)
                                         IN in_Total_Length CHAR(30), -- 15  -- INT(10)
                                         IN in_Helix_Angle_ThreadSpec CHAR(30), 
                                         IN in_Tool_Matl   CHAR(30),
										 IN in_Make        CHAR(30),
                                         IN in_Matl_Geom   CHAR(45),
                                         IN in_Coating     CHAR(30), -- 20
                                         IN in_Operation_UOP CHAR(40), 
                                         IN in_ToolLife_Rg CHAR(30),
                                         IN in_ToolLife_Fn CHAR(30),
                                         IN in_Regrind_Possible CHAR(30),
                                         IN in_Tool_Spec_Tolerance CHAR(30), -- 25
                                         IN in_MOQ CHAR(30),                 
										 IN in_Min_Inventory CHAR(30),
                                         IN in_Lead_Time CHAR(30), 
                                         IN in_Dwg_Ref CHAR(45),
                                         IN in_Remarks CHAR(200), -- 30
                                         IN in_Cutter_List CHAR(200),
                                         IN in_Project_Code CHAR(45), -- 32
                                         IN in_EID_Label CHAR(50) -- 33
                                         -- ,OUT exist_cn int(2)
                                                )
BEGIN
	DECLARE db_uid char(30);
	DECLARE db_uid_calc char(30);
	DECLARE db_aid char(30);
	DECLARE exist_cn INT(2);
	DECLARE db_created_time datetime;
    DECLARE N_Line INT;
	SET @exist_cn = 0;
	SET @db_exist_cn =0;
    SET @db_uid =0;
     
     
	SET @db_type_sno := CONCAT(in_type_sno,'%');
	SET @tool_type   := if(in_tool_type IS NULL OR  in_tool_type = "",NULL,in_tool_type);
	SET @category_code := in_category ;
	SET @uom         := in_uom;
	SET @in_tool_type := in_tool_type; -- 5

	SET @Mfg_Code    := in_Mfg_Code;     
     
	SET @Cutting_Dia := if(in_Cutting_Dia IS NULL OR  in_Cutting_Dia = "", 0,in_Cutting_Dia);
     
	SET @CorRad      := if(in_CorRad IS NULL OR  in_CorRad = "",NULL,in_CorRad);
	If in_type_sno = 16 then -- REAMER
		SET @CorRad  := if(in_CorRad IS NULL OR  in_CorRad = "",0,in_CorRad);
	end if;

	SET @Shank_Dia    := if(in_Shank_Dia IS NULL OR  in_Shank_Dia = "",0,in_Shank_Dia);
	SET @NoOf_Flutes := if(in_NoOf_Flutes IS NULL OR  in_NoOf_Flutes = "",0,in_NoOf_Flutes); -- 10

	SET @Flute_Len   := if(in_Flute_Len IS NULL OR  in_Flute_Len = "",0,in_Flute_Len);
	If in_type_sno = 21 then -- CHAMFER TOOL
		SET @Flute_Len  := if(in_Flute_Len IS NULL OR  in_Flute_Len = "",0,in_Flute_Len);
	end if;     
     
	SET @Neck_Type   := if(in_Neck_Type IS NULL OR  in_Neck_Type = "",0,in_Neck_Type);
	SET @Neck_Len    := if(in_Neck_Len IS NULL OR  in_Neck_Len = "",NULL,in_Neck_Len);
	SET @Neck_Dia    :=  if(in_Neck_Dia IS NULL OR  in_Neck_Dia = "",NULL,in_Neck_Dia); 
	SET @Total_Length := if(in_Total_Length IS NULL OR  in_Total_Length = "",0,in_Total_Length); -- 15
          
	SET @Helix_Angle_ThreadSpec := if(in_Helix_Angle_ThreadSpec IS NULL OR  in_Helix_Angle_ThreadSpec = "",'|',in_Helix_Angle_ThreadSpec);
	If in_type_sno = 29 OR in_type_sno = 33 then -- BURNISHING TOOL, INDEXABLE INSERT
		SET @Helix_Angle_ThreadSpec  := if(in_Helix_Angle_ThreadSpec IS NULL OR  in_Helix_Angle_ThreadSpec = "",0,in_Helix_Angle_ThreadSpec);
	end if;      
     
	SET @Tool_Matl   := if(in_Tool_Matl IS NULL OR  in_Tool_Matl = "",'|',in_Tool_Matl);   
	SET @Make        := in_Make;
	SET @Matl_Geom   := if(in_Matl_Geom IS NULL OR  in_Matl_Geom = "",'|',in_Matl_Geom);
	SET @Coating     := if(in_Coating IS NULL OR  in_Coating = "",'|',in_Coating); -- 20
     
	SET @Operation_UOP :=   if(in_Operation_UOP IS NULL OR  in_Operation_UOP = "",NULL,in_Operation_UOP);
	SET @ToolLife_Rg :=  if(in_ToolLife_Rg IS NULL OR  in_ToolLife_Rg = "",NULL,in_ToolLife_Rg);
	SET @ToolLife_Fn := if(in_ToolLife_Fn IS NULL OR  in_ToolLife_Fn = "",NULL,in_ToolLife_Fn);
     
	SET @Regrind_Possible := if(in_type_sno <> 19 AND in_type_sno <> 20,
                                if(in_Regrind_Possible IS NULL OR  in_Regrind_Possible = "",NULL, in_Regrind_Possible),'|');
	 
	SET @Tool_Spec_Tolerance  := if(in_Tool_Spec_Tolerance IS NULL OR  in_Tool_Spec_Tolerance = "",'NIL',in_Tool_Spec_Tolerance);                                                                                   
     
	SET @MOQ         := in_MOQ;
	SET @Min_Inventory := in_Min_Inventory;
	SET @Lead_Time := in_Lead_Time;
     
	SET @Dwg_Ref     := if(in_Dwg_Ref IS NULL OR  in_Dwg_Ref = "",'N/A',in_Dwg_Ref);
     
	SET @Remarks     := if(in_Remarks IS NULL OR  in_Remarks = "",'NIL',in_Remarks);                                               -- 30
		
		-- SET N_Line := (SELECT INSTR(@Remarks,'|'));        
        -- IF N_Line > 0 then
		-- 	SET @Remarks     :=  (SELECT replace(@Remarks,' | ',CHAR(10)));
		-- end if;

	SET @Cutter_List :=  if(in_Cutter_List IS NULL OR  in_Cutter_List = "",'NIL',in_Cutter_List);
     
	SET @Thread_Hole_Type := if(in_type_sno = 19 OR in_type_sno = 20, 
                                   if(in_Regrind_Possible IS NULL OR  in_Regrind_Possible = "",'|', in_Regrind_Possible),'|');

	SET @Project_Code :=  if(in_Project_Code IS NULL OR  in_Project_Code = "",NULL,in_Project_Code);

	SET @EID :=  if(in_EID_Label IS NULL OR  in_EID_Label = "",NULL,in_EID_Label);    
-- To check if the record exists ---
     
	   select @db_type_sno,@category_code, @uom, @tool_type,@Mfg_Code,@Cutting_Dia,@CorRad,@Shank_Dia,
              @NoOf_Flutes,@Flute_Len,@Neck_Type, @Neck_Len,@Neck_Dia, @Total_Length, @Helix_Angle_ThreadSpec,
              @Tool_Matl, @Make,@coating,@Tool_Spec_Tolerance,@Dwg_Ref,@Thread_Hole_Type;
 
    
    -- AND Tool_code = in_tool_code : HUBBY
    
    -- **CROSS CHECK FOR ITEM REPLICATION**
    
    If (in_type_sno >= 11 AND in_type_sno <= 24) or in_type_sno = 26 THEN -- INCLUSIONS BASED ON SEGREGATION BASED ON TYPE 	
    
		If @Neck_Type = 1 OR @Neck_Type = 2 OR @Neck_Type = 4 THEN -- IN CASE OF NO NECK        
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
                FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1	
					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND CorRad = @CorRad -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Flute_Len = @Flute_Len -- 7
					AND Neck_Type = @Neck_Type -- 8
					AND Neck_Len = @Neck_Len -- 9
					AND Neck_Dia = @Neck_Dia -- 10
					AND Total_Length = @Total_Length -- (15)	-- 11				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 12
					AND Tool_Matl = @Tool_Matl -- 13
					AND Make = @Make -- 14
					AND Coating = @Coating      -- (20)	-- 15				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 16					
					AND Dwg_Ref = @Dwg_Ref -- 17
					AND Thread_Hole_Type = @Thread_Hole_Type;  	-- 18
                    
		elseif @Neck_Type = 3 THEN		
			SELECT count(*),UID,Created_Time INTO @db_exist_cn, @UID,@db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND CorRad = @CorRad -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Flute_Len = @Flute_Len -- 7
					AND Neck_Type = @Neck_Type -- 8
					AND Total_Length = @Total_Length -- (15)	-- 9				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 10
					AND Tool_Matl = @Tool_Matl -- 11
					AND Make = @Make -- 12
					AND Coating = @Coating      -- (20)	-- 13				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 14					
					AND Dwg_Ref = @Dwg_Ref -- 15
					AND Thread_Hole_Type = @Thread_Hole_Type;  	-- 16					
		end if;

    elseIf in_type_sno = 25 THEN -- FORM TOOLS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code    -- 3             
					AND Make = @Make -- 9
					AND Dwg_Ref = @Dwg_Ref; -- 11
                    
    elseIf in_type_sno = 27 THEN -- SHELL MILL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code    -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Total_Length = @Total_Length -- (15)	-- 7				
					AND Tool_Matl = @Tool_Matl -- 8
					AND Make = @Make -- 9
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 10					
					AND Dwg_Ref = @Dwg_Ref; -- 11

    elseIf in_type_sno = 28 THEN -- SHANK MILL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6	
					AND Neck_Type = @Neck_Type -- 7
					AND Neck_Len = @Neck_Len -- 8
					AND Neck_Dia = @Neck_Dia -- 9                    
					AND Total_Length = @Total_Length -- (15) -- 10				
					AND Tool_Matl = @Tool_Matl -- 11
					AND Make = @Make -- 12
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 13					
					AND Dwg_Ref = @Dwg_Ref; -- 14

    elseIf in_type_sno = 29 THEN -- BORING HEAD 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND Neck_Len = @Neck_Len -- 7
					AND Neck_Dia = @Neck_Dia -- 8                    
					AND Total_Length = @Total_Length -- (15) -- 9				
					AND Tool_Matl = @Tool_Matl -- 10
					AND Make = @Make -- 11
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 12					
					AND Dwg_Ref = @Dwg_Ref; -- 13

    elseIf in_type_sno = 29 THEN -- BORING HEAD 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND Neck_Len = @Neck_Len -- 7
					AND Neck_Dia = @Neck_Dia -- 8                    
					AND Total_Length = @Total_Length -- (15) -- 9				
					AND Tool_Matl = @Tool_Matl -- 10
					AND Make = @Make -- 11
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 12					
					AND Dwg_Ref = @Dwg_Ref; -- 13

   elseIf in_type_sno = 30 THEN -- BORING BAR 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
 					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND Shank_Dia = @Shank_Dia -- 4
                    AND Neck_Type = @Neck_Type -- 5
					AND Neck_Len = @Neck_Len -- 6
					AND Neck_Dia = @Neck_Dia -- 7                    
					AND Total_Length = @Total_Length -- (15) -- 8				
					AND Tool_Matl = @Tool_Matl -- 9
					AND Make = @Make -- 10
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 11					
					AND Dwg_Ref = @Dwg_Ref; -- 12

    elseIf in_type_sno = 31 THEN -- BORING TOOL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
                    AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
                    AND Neck_Type = @Neck_Type -- 8
					AND Neck_Len = @Neck_Len -- 9
					AND Neck_Dia = @Neck_Dia -- 10                    
					AND Total_Length = @Total_Length -- (15) -- 11				
					AND Tool_Matl = @Tool_Matl -- 12
					AND Make = @Make -- 13
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 14					
					AND Dwg_Ref = @Dwg_Ref; -- 15
                    
     elseIf in_type_sno = 32 THEN -- TURNING TOOL HOLDER 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Shank_Dia = @Shank_Dia -- 4
					AND Neck_Dia = @Neck_Dia -- 5                    
					AND Total_Length = @Total_Length -- (15) -- 6				
					AND Tool_Matl = @Tool_Matl -- 7
					AND Make = @Make -- 8
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 9					
					AND Dwg_Ref = @Dwg_Ref; -- 10
                    
     elseIf in_type_sno = 33 OR in_type_sno = 34 THEN -- TOOL INSERTS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2                    
					AND Mfg_Code = @Mfg_Code     -- 3     
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
                    AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6
                    AND Flute_Len = @Flute_Len -- 7
                    AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 8
					AND Tool_Matl = @Tool_Matl -- 9
					AND Make = @Make -- 10
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance; -- (25) -- 11					

    elseif in_type_sno = 35 THEN -- ANGLE HEAD TOOLS 		    
		If @Neck_Type <> 3 THEN -- IN CASE OF NO NECK		
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom	-- 1
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
					AND Flute_Len = @Flute_Len -- 8
					AND Neck_Type = @Neck_Type -- 9
					AND Neck_Len = @Neck_Len -- 10
					AND Neck_Dia = @Neck_Dia -- 11
					AND Total_Length = @Total_Length -- (15)	-- 12				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 13
					AND Tool_Matl = @Tool_Matl -- 14
					AND Make = @Make -- 15
					AND Coating = @Coating      -- (20)	-- 16				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 17					
					AND Dwg_Ref = @Dwg_Ref; -- 18
                    
		elseif @Neck_Type = 3 THEN		
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID,@db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom	-- 1
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
					AND Flute_Len = @Flute_Len -- 8
					AND Neck_Type = @Neck_Type -- 9
					AND Total_Length = @Total_Length -- (15)	-- 10				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 11
					AND Tool_Matl = @Tool_Matl -- 12
					AND Make = @Make -- 13
					AND Coating = @Coating      -- (20)	-- 14				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 15					
					AND Dwg_Ref = @Dwg_Ref; -- 16				
		end if;                 

     elseIf in_type_sno = 36 OR in_type_sno = 38 THEN -- SPARE SCREWS AND SPARES 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2                    
					AND Make = @Make; -- 3

     elseIf in_type_sno = 37 THEN -- KEYS FOR SCREWS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2     
                    AND Neck_Len = @Neck_Len -- 3
					AND Make = @Make; -- 4                   
	end if;
        
-- Based on the count record is created or just the count of the existing record is sent to VB/net
           
-- MAKE CODE FOR CROSS CHECKING MFG CODES ALONE AND ASK FOR CONFIRMATION IF AN MFG CODE AND 
-- MAKE MATCHES - EVEN THIS PERMISSION IS ALLOWED ONLY IN CASE OF SOLID CARBIDE TOOLS (HANDLED IN VB)
            
	SET @exist_cn =@db_exist_cn;

	IF @db_exist_cn = 0 THEN
		SELECT max(UID) into @db_uid from tools_list where UID like @db_type_sno;
          
        SET @db_uid := if(@db_uid IS NULL OR  @db_uid = "", 0,@db_uid); -- RESETTING # IN CASE OF NULL VALUE
        
        -- oct 25th madhu starts
        IF @db_uid >0 THEN -- REGULAR INCREMENTED ITEM IN THE TOOL LIST
			INSERT INTO MADHU1(NUMBER11) VALUES ('INSIDE IF');
			SET db_uid_calc = @db_uid +1;             
			-- Setting AID by Concatinating tool code + last four digit of UID
			SET @db_aid = concat(concat(in_tool_code,'-'),substr(db_uid_calc, 3,6));
        ELSEIF @db_uid =0 THEN -- VERY FIRST ITEM IN THE TOOL LIST
			SET db_uid_calc = CONCAT(in_type_sno,"0001");
			-- Setting AID by Concating tool code - last four digit of UID
			SET @db_aid = concat(concat(in_tool_code,'-'),substr(db_uid_calc, 3,6));            
	    END IF;
        -- oct 25th madhu ends
        
        COMMIT;       
		insert into ft_tools_inv.tools_list (Category_Code,UID,AID,UOM, Tool_Type, Mfg_Code,Cutting_Dia,CorRad,Shank_Dia,
					NoOf_Flutes,Flute_Len,Neck_Type,Neck_Len,Neck_Dia,Total_Length,Helix_Angle_ThreadSpec,Tool_Matl,Make,
					Matl_Geom,Coating,Operation_UOP,ToolLife_Rg,ToolLife_Fn,Regrind_Possible,Tool_Spec_Tolerance,MOQ,Min_Inventory,Lead_Time,
					Dwg_Ref,Remarks,Cutter_List,Thread_Hole_Type,Project_Code,Created_Time,Creator_ID) 
		values(@category_code,
					   db_uid_calc,
					   @db_aid,
					   @uom,
					   @tool_type,
					   @Mfg_Code,
					   @Cutting_Dia,
					   @CorRad,
					   @Shank_Dia,
					   @NoOf_Flutes,
					   @Flute_Len,
					   @Neck_Type,
					   @Neck_Len,
					   @Neck_Dia,
					   @Total_Length,
					   @Helix_Angle_ThreadSpec,
					   @Tool_Matl,
					   @Make,
					   @Matl_Geom,
					   @Coating,
					   @Operation_UOP,
					   @ToolLife_Rg,
					   @ToolLife_Fn,
					   @Regrind_Possible,
					   @Tool_Spec_Tolerance,
					   @MOQ,
					   @Min_Inventory, 
					   @Lead_Time,
					   @Dwg_Ref,
					   @Remarks,	
					   @Cutter_List,
					   @Thread_Hole_Type,
                       @Project_Code,
					   current_timestamp,
                       @EID);
		    
		truncate table result_table;
		insert into result_table(data_exist,uid,created_date) values(@exist_cn,db_uid_calc,current_timestamp); 
            
	ELSE
    
		insert into result_table(data_exist,uid,created_date) values(@exist_cn,@Uid,@db_created_time); -- @db_created_time
		
        Update  result_table
        set created_date = (select created_time 
							  from tools_list
							  where  UID= @Uid);
        
    END IF;
                 
	commit;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!50003 DROP PROCEDURE IF EXISTS `Create_tools_masterlist` */;
/*!50003 SET @saved_cs_client      = @@character_set_client */ ;
/*!50003 SET @saved_cs_results     = @@character_set_results */ ;
/*!50003 SET @saved_col_connection = @@collation_connection */ ;
/*!50003 SET character_set_client  = utf8 */ ;
/*!50003 SET character_set_results = utf8 */ ;
/*!50003 SET collation_connection  = utf8_general_ci */ ;
/*!50003 SET @saved_sql_mode       = @@sql_mode */ ;
/*!50003 SET sql_mode              = 'STRICT_TRANS_TABLES,NO_AUTO_CREATE_USER,NO_ENGINE_SUBSTITUTION' */ ;
DELIMITER ;;
CREATE DEFINER=`root`@`localhost` PROCEDURE `Create_tools_masterlist`(IN in_type_sno INT(4) ,
                                         IN in_tool_code CHAR(30),
                                         IN in_Category CHAR(30),
                                         IN in_uom         CHAR(30),
                                         IN in_tool_type   CHAR(45), -- 5
										 IN in_Mfg_Code    CHAR(45), 
										 IN in_Cutting_Dia CHAR(30), -- DOUBLE
                                         IN in_CorRad      CHAR(30),
										 IN in_Shank_Dia    CHAR(30), -- DOUBLE
                                         IN in_NoOf_Flutes CHAR(30), -- 10  -- INT(10)
                                         IN in_Flute_Len   CHAR(30), -- DOUBLE
                                         IN in_Neck_Type   CHAR(30),
                                         IN in_Neck_Len    CHAR(30), -- INT(10)
                                         IN in_Neck_Dia    CHAR(30), -- INT(10)
                                         IN in_Total_Length CHAR(30), -- 15  -- INT(10)
                                         IN in_Helix_Angle_ThreadSpec CHAR(30), 
                                         IN in_Tool_Matl   CHAR(30),
										 IN in_Make        CHAR(30),
                                         IN in_Matl_Geom   CHAR(45),
                                         IN in_Coating     CHAR(30), -- 20
                                         IN in_Operation_UOP CHAR(40), 
                                         IN in_ToolLife_Rg CHAR(30),
                                         IN in_ToolLife_Fn CHAR(30),
                                         IN in_Regrind_Possible CHAR(30),
                                         IN in_Tool_Spec_Tolerance CHAR(30), -- 25
                                         IN in_MOQ CHAR(30),                 
										 IN in_Min_Inventory CHAR(30),
                                         IN in_Lead_Time CHAR(30), 
                                         IN in_Dwg_Ref CHAR(45),
                                         IN in_Remarks CHAR(200), -- 30
                                         IN in_Cutter_List CHAR(200),
                                         IN in_Project_Code CHAR(45), -- 32
                                         IN in_EID_Label CHAR(50) -- 33
                                         -- ,OUT exist_cn int(2)
                                                )
BEGIN
	DECLARE db_uid char(30);
	DECLARE db_uid_calc char(30);
	DECLARE db_aid char(30);
	DECLARE exist_cn INT(2);
	DECLARE db_created_time datetime;
    DECLARE N_Line INT;
	SET @exist_cn = 0;
	SET @db_exist_cn =0;
    SET @db_uid =0;
     
     
	SET @db_type_sno := CONCAT(in_type_sno,'%');
	SET @tool_type   := if(in_tool_type IS NULL OR  in_tool_type = "",NULL,in_tool_type);
	SET @category_code := in_category ;
	SET @uom         := in_uom;
	SET @in_tool_type := in_tool_type; -- 5

	SET @Mfg_Code    := in_Mfg_Code;     
     
	SET @Cutting_Dia := if(in_Cutting_Dia IS NULL OR  in_Cutting_Dia = "", 0,in_Cutting_Dia);
     
	SET @CorRad      := if(in_CorRad IS NULL OR  in_CorRad = "",NULL,in_CorRad);
	If in_type_sno = 16 then -- REAMER
		SET @CorRad  := if(in_CorRad IS NULL OR  in_CorRad = "",0,in_CorRad);
	end if;

	SET @Shank_Dia    := if(in_Shank_Dia IS NULL OR  in_Shank_Dia = "",0,in_Shank_Dia);
	SET @NoOf_Flutes := if(in_NoOf_Flutes IS NULL OR  in_NoOf_Flutes = "",0,in_NoOf_Flutes); -- 10

	SET @Flute_Len   := if(in_Flute_Len IS NULL OR  in_Flute_Len = "",0,in_Flute_Len);
	If in_type_sno = 21 then -- CHAMFER TOOL
		SET @Flute_Len  := if(in_Flute_Len IS NULL OR  in_Flute_Len = "",0,in_Flute_Len);
	end if;     
     
	SET @Neck_Type   := if(in_Neck_Type IS NULL OR  in_Neck_Type = "",0,in_Neck_Type);
	SET @Neck_Len    := if(in_Neck_Len IS NULL OR  in_Neck_Len = "",NULL,in_Neck_Len);
	SET @Neck_Dia    :=  if(in_Neck_Dia IS NULL OR  in_Neck_Dia = "",NULL,in_Neck_Dia); 
	SET @Total_Length := if(in_Total_Length IS NULL OR  in_Total_Length = "",0,in_Total_Length); -- 15
          
	SET @Helix_Angle_ThreadSpec := if(in_Helix_Angle_ThreadSpec IS NULL OR  in_Helix_Angle_ThreadSpec = "",'|',in_Helix_Angle_ThreadSpec);
	If in_type_sno = 29 OR in_type_sno = 33 then -- BURNISHING TOOL, INDEXABLE INSERT
		SET @Helix_Angle_ThreadSpec  := if(in_Helix_Angle_ThreadSpec IS NULL OR  in_Helix_Angle_ThreadSpec = "",0,in_Helix_Angle_ThreadSpec);
	end if;      
     
	SET @Tool_Matl   := if(in_Tool_Matl IS NULL OR  in_Tool_Matl = "",'|',in_Tool_Matl);   
	SET @Make        := in_Make;
	SET @Matl_Geom   := if(in_Matl_Geom IS NULL OR  in_Matl_Geom = "",'|',in_Matl_Geom);
	SET @Coating     := if(in_Coating IS NULL OR  in_Coating = "",'|',in_Coating); -- 20
     
	SET @Operation_UOP :=   if(in_Operation_UOP IS NULL OR  in_Operation_UOP = "",NULL,in_Operation_UOP);
	SET @ToolLife_Rg :=  if(in_ToolLife_Rg IS NULL OR  in_ToolLife_Rg = "",NULL,in_ToolLife_Rg);
	SET @ToolLife_Fn := if(in_ToolLife_Fn IS NULL OR  in_ToolLife_Fn = "",NULL,in_ToolLife_Fn);
     
	SET @Regrind_Possible := if(in_type_sno <> 19 AND in_type_sno <> 20,
                                if(in_Regrind_Possible IS NULL OR  in_Regrind_Possible = "",NULL, in_Regrind_Possible),'|');
	 
	SET @Tool_Spec_Tolerance  := if(in_Tool_Spec_Tolerance IS NULL OR  in_Tool_Spec_Tolerance = "",'NIL',in_Tool_Spec_Tolerance);                                                                                   
     
	SET @MOQ         := in_MOQ;
	SET @Min_Inventory := in_Min_Inventory;
	SET @Lead_Time := in_Lead_Time;
     
	SET @Dwg_Ref     := if(in_Dwg_Ref IS NULL OR  in_Dwg_Ref = "",'N/A',in_Dwg_Ref);
     
	SET @Remarks     := if(in_Remarks IS NULL OR  in_Remarks = "",'NIL',in_Remarks);                                               -- 30
		
		-- SET N_Line := (SELECT INSTR(@Remarks,'|'));        
        -- IF N_Line > 0 then
		-- 	SET @Remarks     :=  (SELECT replace(@Remarks,' | ',CHAR(10)));
		-- end if;

	SET @Cutter_List :=  if(in_Cutter_List IS NULL OR  in_Cutter_List = "",'NIL',in_Cutter_List);
     
	SET @Thread_Hole_Type := if(in_type_sno = 19 OR in_type_sno = 20, 
                                   if(in_Regrind_Possible IS NULL OR  in_Regrind_Possible = "",'|', in_Regrind_Possible),'|');

	SET @Project_Code :=  if(in_Project_Code IS NULL OR  in_Project_Code = "",NULL,in_Project_Code);

	SET @EID :=  if(in_EID_Label IS NULL OR  in_EID_Label = "",NULL,in_EID_Label);    
-- To check if the record exists ---
     
	   select @db_type_sno,@category_code, @uom, @tool_type,@Mfg_Code,@Cutting_Dia,@CorRad,@Shank_Dia,
              @NoOf_Flutes,@Flute_Len,@Neck_Type, @Neck_Len,@Neck_Dia, @Total_Length, @Helix_Angle_ThreadSpec,
              @Tool_Matl, @Make,@coating,@Tool_Spec_Tolerance,@Dwg_Ref,@Thread_Hole_Type;
 
    
    -- AND Tool_code = in_tool_code : HUBBY
    
    -- **CROSS CHECK FOR ITEM REPLICATION**
    
    If (in_type_sno >= 11 AND in_type_sno <= 24) or in_type_sno = 26 THEN -- INCLUSIONS BASED ON SEGREGATION BASED ON TYPE 	
    
		If @Neck_Type = 1 OR @Neck_Type = 2 OR @Neck_Type = 4 THEN -- IN CASE OF NO NECK        
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
                FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1	
					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND CorRad = @CorRad -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Flute_Len = @Flute_Len -- 7
					AND Neck_Type = @Neck_Type -- 8
					AND Neck_Len = @Neck_Len -- 9
					AND Neck_Dia = @Neck_Dia -- 10
					AND Total_Length = @Total_Length -- (15)	-- 11				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 12
					AND Tool_Matl = @Tool_Matl -- 13
					AND Make = @Make -- 14
					AND Coating = @Coating      -- (20)	-- 15				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 16					
					AND Dwg_Ref = @Dwg_Ref -- 17
					AND Thread_Hole_Type = @Thread_Hole_Type;  	-- 18
                    
		elseif @Neck_Type = 3 THEN		
			SELECT count(*),UID,Created_Time INTO @db_exist_cn, @UID,@db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND CorRad = @CorRad -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Flute_Len = @Flute_Len -- 7
					AND Neck_Type = @Neck_Type -- 8
					AND Total_Length = @Total_Length -- (15)	-- 9				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 10
					AND Tool_Matl = @Tool_Matl -- 11
					AND Make = @Make -- 12
					AND Coating = @Coating      -- (20)	-- 13				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 14					
					AND Dwg_Ref = @Dwg_Ref -- 15
					AND Thread_Hole_Type = @Thread_Hole_Type;  	-- 16					
		end if;

    elseIf in_type_sno = 25 THEN -- FORM TOOLS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code    -- 3             
					AND Make = @Make -- 9
					AND Dwg_Ref = @Dwg_Ref; -- 11
                    
    elseIf in_type_sno = 27 THEN -- SHELL MILL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code    -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6				
					AND Total_Length = @Total_Length -- (15)	-- 7				
					AND Tool_Matl = @Tool_Matl -- 8
					AND Make = @Make -- 9
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 10					
					AND Dwg_Ref = @Dwg_Ref; -- 11

    elseIf in_type_sno = 28 THEN -- SHANK MILL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND Shank_Dia = @Shank_Dia -- 5
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6	
					AND Neck_Type = @Neck_Type -- 7
					AND Neck_Len = @Neck_Len -- 8
					AND Neck_Dia = @Neck_Dia -- 9                    
					AND Total_Length = @Total_Length -- (15) -- 10				
					AND Tool_Matl = @Tool_Matl -- 11
					AND Make = @Make -- 12
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 13					
					AND Dwg_Ref = @Dwg_Ref; -- 14

    elseIf in_type_sno = 29 THEN -- BORING HEAD 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND Neck_Len = @Neck_Len -- 7
					AND Neck_Dia = @Neck_Dia -- 8                    
					AND Total_Length = @Total_Length -- (15) -- 9				
					AND Tool_Matl = @Tool_Matl -- 10
					AND Make = @Make -- 11
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 12					
					AND Dwg_Ref = @Dwg_Ref; -- 13

    elseIf in_type_sno = 29 THEN -- BORING HEAD 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND Neck_Len = @Neck_Len -- 7
					AND Neck_Dia = @Neck_Dia -- 8                    
					AND Total_Length = @Total_Length -- (15) -- 9				
					AND Tool_Matl = @Tool_Matl -- 10
					AND Make = @Make -- 11
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 12					
					AND Dwg_Ref = @Dwg_Ref; -- 13

   elseIf in_type_sno = 30 THEN -- BORING BAR 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
 					AND Mfg_Code = @Mfg_Code     -- 2             
					AND Cutting_Dia = @Cutting_Dia -- 3
					AND Shank_Dia = @Shank_Dia -- 4
                    AND Neck_Type = @Neck_Type -- 5
					AND Neck_Len = @Neck_Len -- 6
					AND Neck_Dia = @Neck_Dia -- 7                    
					AND Total_Length = @Total_Length -- (15) -- 8				
					AND Tool_Matl = @Tool_Matl -- 9
					AND Make = @Make -- 10
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 11					
					AND Dwg_Ref = @Dwg_Ref; -- 12

    elseIf in_type_sno = 31 THEN -- BORING TOOL 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
                    AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
                    AND Neck_Type = @Neck_Type -- 8
					AND Neck_Len = @Neck_Len -- 9
					AND Neck_Dia = @Neck_Dia -- 10                    
					AND Total_Length = @Total_Length -- (15) -- 11				
					AND Tool_Matl = @Tool_Matl -- 12
					AND Make = @Make -- 13
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 14					
					AND Dwg_Ref = @Dwg_Ref; -- 15
                    
     elseIf in_type_sno = 32 THEN -- TURNING TOOL HOLDER 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Shank_Dia = @Shank_Dia -- 4
					AND Neck_Dia = @Neck_Dia -- 5                    
					AND Total_Length = @Total_Length -- (15) -- 6				
					AND Tool_Matl = @Tool_Matl -- 7
					AND Make = @Make -- 8
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 9					
					AND Dwg_Ref = @Dwg_Ref; -- 10
                    
     elseIf in_type_sno = 33 OR in_type_sno = 34 THEN -- TOOL INSERTS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
                    AND Tool_type = @tool_type -- 2                    
					AND Mfg_Code = @Mfg_Code     -- 3     
					AND Cutting_Dia = @Cutting_Dia -- 4
                    AND CorRad = @CorRad -- 5
                    AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 6
                    AND Flute_Len = @Flute_Len -- 7
                    AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 8
					AND Tool_Matl = @Tool_Matl -- 9
					AND Make = @Make -- 10
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance; -- (25) -- 11					

    elseif in_type_sno = 35 THEN -- ANGLE HEAD TOOLS 		    
		If @Neck_Type <> 3 THEN -- IN CASE OF NO NECK		
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom	-- 1
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
					AND Flute_Len = @Flute_Len -- 8
					AND Neck_Type = @Neck_Type -- 9
					AND Neck_Len = @Neck_Len -- 10
					AND Neck_Dia = @Neck_Dia -- 11
					AND Total_Length = @Total_Length -- (15)	-- 12				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 13
					AND Tool_Matl = @Tool_Matl -- 14
					AND Make = @Make -- 15
					AND Coating = @Coating      -- (20)	-- 16				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 17					
					AND Dwg_Ref = @Dwg_Ref; -- 18
                    
		elseif @Neck_Type = 3 THEN		
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID,@db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom	-- 1
                    AND Tool_type = @tool_type -- 2
					AND Mfg_Code = @Mfg_Code     -- 3             
					AND Cutting_Dia = @Cutting_Dia -- 4
					AND CorRad = @CorRad -- 5
					AND Shank_Dia = @Shank_Dia -- 6
					AND NoOf_Flutes = @NoOf_Flutes -- (10)	-- 7
					AND Flute_Len = @Flute_Len -- 8
					AND Neck_Type = @Neck_Type -- 9
					AND Total_Length = @Total_Length -- (15)	-- 10				
					AND Helix_Angle_ThreadSpec = @Helix_Angle_ThreadSpec -- 11
					AND Tool_Matl = @Tool_Matl -- 12
					AND Make = @Make -- 13
					AND Coating = @Coating      -- (20)	-- 14				
					AND Tool_Spec_Tolerance = @Tool_Spec_Tolerance -- (25) -- 15					
					AND Dwg_Ref = @Dwg_Ref; -- 16				
		end if;                 

     elseIf in_type_sno = 36 OR in_type_sno = 38 THEN -- SPARE SCREWS AND SPARES 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2                    
					AND Make = @Make; -- 3

     elseIf in_type_sno = 37 THEN -- KEYS FOR SCREWS 
			SELECT count(*) ,UID,Created_Time INTO @db_exist_cn, @UID , @db_created_time -- , @db_created_time
				FROM tools_master_list 
					WHERE uid like @db_type_sno
					AND Category_code = @category_code 
					AND UOM = @uom		-- 1			
					AND Mfg_Code = @Mfg_Code     -- 2     
                    AND Neck_Len = @Neck_Len -- 3
					AND Make = @Make; -- 4                   
	end if;
        
-- Based on the count record is created or just the count of the existing record is sent to VB/net
           
-- MAKE CODE FOR CROSS CHECKING MFG CODES ALONE AND ASK FOR CONFIRMATION IF AN MFG CODE AND 
-- MAKE MATCHES - EVEN THIS PERMISSION IS ALLOWED ONLY IN CASE OF SOLID CARBIDE TOOLS (HANDLED IN VB)
            
	SET @exist_cn =@db_exist_cn;

	IF @db_exist_cn = 0 THEN
		SELECT max(UID) into @db_uid from tools_master_list where UID like @db_type_sno;
          
        SET @db_uid := if(@db_uid IS NULL OR  @db_uid = "", 0,@db_uid); -- RESETTING # IN CASE OF NULL VALUE
        
        -- oct 25th madhu starts
        IF @db_uid >0 THEN -- REGULAR INCREMENTED ITEM IN THE TOOL LIST
			SET db_uid_calc = @db_uid +1;             
			-- Setting AID by Concatinating tool code + last four digit of UID
			SET @db_aid = concat(concat(in_tool_code,'-'),substr(db_uid_calc, 3,6));
        ELSEIF @db_uid =0 THEN -- VERY FIRST ITEM IN THE TOOL LIST
			SET db_uid_calc = CONCAT(in_type_sno,"0001");
			-- Setting AID by Concating tool code - last four digit of UID
			SET @db_aid = concat(concat(in_tool_code,'-'),substr(db_uid_calc, 3,6));            
	    END IF;
        -- oct 25th madhu ends
        
        COMMIT;       
		insert into ft_tools_inv.tools_master_list (Category_Code,UID,AID,UOM, Tool_Type, Mfg_Code,Cutting_Dia,CorRad,Shank_Dia,
					NoOf_Flutes,Flute_Len,Neck_Type,Neck_Len,Neck_Dia,Total_Length,Helix_Angle_ThreadSpec,Tool_Matl,Make,
					Matl_Geom,Coating,Operation_UOP,ToolLife_Rg,ToolLife_Fn,Regrind_Possible,Tool_Spec_Tolerance,MOQ,Min_Inventory,Lead_Time,
					Dwg_Ref,Remarks,Cutter_List,Thread_Hole_Type,Project_Code,Created_Time,Creator_ID) 
		values(@category_code,
					   db_uid_calc,
					   @db_aid,
					   @uom,
					   @tool_type,
					   @Mfg_Code,
					   @Cutting_Dia,
					   @CorRad,
					   @Shank_Dia,
					   @NoOf_Flutes,
					   @Flute_Len,
					   @Neck_Type,
					   @Neck_Len,
					   @Neck_Dia,
					   @Total_Length,
					   @Helix_Angle_ThreadSpec,
					   @Tool_Matl,
					   @Make,
					   @Matl_Geom,
					   @Coating,
					   @Operation_UOP,
					   @ToolLife_Rg,
					   @ToolLife_Fn,
					   @Regrind_Possible,
					   @Tool_Spec_Tolerance,
					   @MOQ,
					   @Min_Inventory, 
					   @Lead_Time,
					   @Dwg_Ref,
					   @Remarks,	
					   @Cutter_List,
					   @Thread_Hole_Type,
                       @Project_Code,
					   current_timestamp,
                       @EID);
		    
		truncate table result_table;
		insert into result_table(data_exist,uid,created_date) values(@exist_cn,db_uid_calc,current_timestamp); 
            
	ELSE
    
		insert into result_table(data_exist,uid,created_date) values(@exist_cn,@Uid,@db_created_time); -- @db_created_time
		
        Update  result_table
        set created_date = (select created_time 
							  from tools_master_list
							  where  UID= @Uid);
        
    END IF;
                 
	commit;
END ;;
DELIMITER ;
/*!50003 SET sql_mode              = @saved_sql_mode */ ;
/*!50003 SET character_set_client  = @saved_cs_client */ ;
/*!50003 SET character_set_results = @saved_cs_results */ ;
/*!50003 SET collation_connection  = @saved_col_connection */ ;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2019-03-01 16:22:20
