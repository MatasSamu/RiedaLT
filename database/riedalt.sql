-- MySQL dump 10.13  Distrib 8.4.13, for Win64 (x86_64)
--
-- Host: localhost    Database: riedalt
-- ------------------------------------------------------
-- Server version	8.4.13

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `riedalt`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `riedalt` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `riedalt`;

--
-- Table structure for table `aptarnauja`
--

DROP TABLE IF EXISTS `aptarnauja`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aptarnauja` (
  `fk_Automobilisid_Automobilis` int NOT NULL,
  `fk_Darbuotojasid_Darbuotojas` int NOT NULL,
  PRIMARY KEY (`fk_Automobilisid_Automobilis`,`fk_Darbuotojasid_Darbuotojas`),
  KEY `fk_Aptarnauja_2` (`fk_Darbuotojasid_Darbuotojas`),
  CONSTRAINT `fk_Aptarnauja_1` FOREIGN KEY (`fk_Automobilisid_Automobilis`) REFERENCES `automobilis` (`id_Automobilis`),
  CONSTRAINT `fk_Aptarnauja_2` FOREIGN KEY (`fk_Darbuotojasid_Darbuotojas`) REFERENCES `darbuotojas` (`id_Darbuotojas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aptarnauja`
--

LOCK TABLES `aptarnauja` WRITE;
/*!40000 ALTER TABLE `aptarnauja` DISABLE KEYS */;
/*!40000 ALTER TABLE `aptarnauja` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ataskaita`
--

DROP TABLE IF EXISTS `ataskaita`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ataskaita` (
  `pavadinimas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `data` date NOT NULL,
  `tipas` int NOT NULL,
  `id_Ataskaita` int NOT NULL AUTO_INCREMENT,
  `fk_Darbuotojasid_Darbuotojas` int NOT NULL,
  `laikotarpio pradžia` date DEFAULT NULL,
  `laikotarpio pabaiga` date DEFAULT NULL,
  `turinys` longtext COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`id_Ataskaita`),
  KEY `fk_Ataskaita_1` (`tipas`),
  KEY `fk_Ataskaita_2` (`fk_Darbuotojasid_Darbuotojas`),
  CONSTRAINT `fk_Ataskaita_1` FOREIGN KEY (`tipas`) REFERENCES `ataskaitos_tipas` (`id_Ataskaitos tipas`),
  CONSTRAINT `fk_Ataskaita_2` FOREIGN KEY (`fk_Darbuotojasid_Darbuotojas`) REFERENCES `darbuotojas` (`id_Darbuotojas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ataskaita`
--

LOCK TABLES `ataskaita` WRITE;
/*!40000 ALTER TABLE `ataskaita` DISABLE KEYS */;
/*!40000 ALTER TABLE `ataskaita` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ataskaitos_tipas`
--

DROP TABLE IF EXISTS `ataskaitos_tipas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ataskaitos_tipas` (
  `id_Ataskaitos tipas` int NOT NULL,
  `name` varchar(9) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Ataskaitos tipas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ataskaitos_tipas`
--

LOCK TABLES `ataskaitos_tipas` WRITE;
/*!40000 ALTER TABLE `ataskaitos_tipas` DISABLE KEYS */;
INSERT INTO `ataskaitos_tipas` VALUES (1,'Užimtumo'),(2,'Finansinė'),(3,'Žalų');
/*!40000 ALTER TABLE `ataskaitos_tipas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `atsiliepimas`
--

DROP TABLE IF EXISTS `atsiliepimas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `atsiliepimas` (
  `tekstas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `įvertinimas` double NOT NULL,
  `data` date NOT NULL,
  `id_Atsiliepimas` int NOT NULL AUTO_INCREMENT,
  `fk_Klientasid_Klientas` int NOT NULL,
  PRIMARY KEY (`id_Atsiliepimas`),
  KEY `fk_Atsiliepimas_1` (`fk_Klientasid_Klientas`),
  CONSTRAINT `fk_Atsiliepimas_1` FOREIGN KEY (`fk_Klientasid_Klientas`) REFERENCES `klientas` (`id_Klientas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `atsiliepimas`
--

LOCK TABLES `atsiliepimas` WRITE;
/*!40000 ALTER TABLE `atsiliepimas` DISABLE KEYS */;
/*!40000 ALTER TABLE `atsiliepimas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `automobilio_būsena`
--

DROP TABLE IF EXISTS `automobilio_būsena`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `automobilio_būsena` (
  `id_Automobilio būsena` int NOT NULL,
  `name` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Automobilio būsena`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `automobilio_būsena`
--

LOCK TABLES `automobilio_būsena` WRITE;
/*!40000 ALTER TABLE `automobilio_būsena` DISABLE KEYS */;
INSERT INTO `automobilio_būsena` VALUES (1,'Laisva'),(2,'Rezervuota'),(3,'Tvarkoma'),(4,'Kita');
/*!40000 ALTER TABLE `automobilio_būsena` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `automobilis`
--

DROP TABLE IF EXISTS `automobilis`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `automobilis` (
  `markė` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `metai` int NOT NULL,
  `modelis` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `rida` double NOT NULL,
  `valstybiniai numeriai` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `vin kodas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `paros kaina` decimal(10,2) NOT NULL,
  `vietų skaičius` int NOT NULL,
  `bagažinės litražas` double NOT NULL,
  `kuro suvartojimas` double NOT NULL,
  `būsena` int NOT NULL,
  `kuro tipas` int NOT NULL,
  `pavarų dėžė` int NOT NULL,
  `kėbulo tipas` int NOT NULL,
  `id_Automobilis` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`id_Automobilis`),
  KEY `fk_Automobilis_1` (`kuro tipas`),
  KEY `fk_Automobilis_2` (`pavarų dėžė`),
  KEY `fk_Automobilis_3` (`kėbulo tipas`),
  KEY `fk_Automobilis_4` (`būsena`),
  CONSTRAINT `fk_Automobilis_1` FOREIGN KEY (`kuro tipas`) REFERENCES `kuro_tipas` (`id_Kuro tipas`),
  CONSTRAINT `fk_Automobilis_2` FOREIGN KEY (`pavarų dėžė`) REFERENCES `pavarų_dėžė` (`id_Pavarų dėžė`),
  CONSTRAINT `fk_Automobilis_3` FOREIGN KEY (`kėbulo tipas`) REFERENCES `kėbulo_tipas` (`id_Kėbulo tipas`),
  CONSTRAINT `fk_Automobilis_4` FOREIGN KEY (`būsena`) REFERENCES `automobilio_būsena` (`id_Automobilio būsena`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `automobilis`
--

LOCK TABLES `automobilis` WRITE;
/*!40000 ALTER TABLE `automobilis` DISABLE KEYS */;
/*!40000 ALTER TABLE `automobilis` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `darbuotojas`
--

DROP TABLE IF EXISTS `darbuotojas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `darbuotojas` (
  `vardas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `pavardė` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tabelio nr.` int NOT NULL,
  `darbo stažas` double NOT NULL,
  `elpaštas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `telefonas` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `pareigos` int NOT NULL,
  `id_Darbuotojas` int NOT NULL AUTO_INCREMENT,
  `slaptažodžio maiša` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id_Darbuotojas`),
  KEY `fk_Darbuotojas_1` (`pareigos`),
  CONSTRAINT `fk_Darbuotojas_1` FOREIGN KEY (`pareigos`) REFERENCES `darbuotojų_pareigos` (`id_Darbuotojų pareigos`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `darbuotojas`
--

LOCK TABLES `darbuotojas` WRITE;
/*!40000 ALTER TABLE `darbuotojas` DISABLE KEYS */;
/*!40000 ALTER TABLE `darbuotojas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `darbuotojų_pareigos`
--

DROP TABLE IF EXISTS `darbuotojų_pareigos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `darbuotojų_pareigos` (
  `id_Darbuotojų pareigos` int NOT NULL,
  `name` varchar(16) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Darbuotojų pareigos`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `darbuotojų_pareigos`
--

LOCK TABLES `darbuotojų_pareigos` WRITE;
/*!40000 ALTER TABLE `darbuotojų_pareigos` DISABLE KEYS */;
INSERT INTO `darbuotojų_pareigos` VALUES (1,'vairuotojas'),(2,'administratorius');
/*!40000 ALTER TABLE `darbuotojų_pareigos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `klientas`
--

DROP TABLE IF EXISTS `klientas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `klientas` (
  `pavardė` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `vardas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `elPaštas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `telefonas` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `gimimo data` date NOT NULL,
  `id_Klientas` int NOT NULL AUTO_INCREMENT,
  `slaptažodžio maiša` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id_Klientas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `klientas`
--

LOCK TABLES `klientas` WRITE;
/*!40000 ALTER TABLE `klientas` DISABLE KEYS */;
/*!40000 ALTER TABLE `klientas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `kuro_tipas`
--

DROP TABLE IF EXISTS `kuro_tipas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `kuro_tipas` (
  `id_Kuro tipas` int NOT NULL,
  `name` varchar(9) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Kuro tipas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `kuro_tipas`
--

LOCK TABLES `kuro_tipas` WRITE;
/*!40000 ALTER TABLE `kuro_tipas` DISABLE KEYS */;
INSERT INTO `kuro_tipas` VALUES (1,'benzinas'),(2,'dyzelinas'),(3,'elektra'),(4,'hibridas');
/*!40000 ALTER TABLE `kuro_tipas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `kėbulo_tipas`
--

DROP TABLE IF EXISTS `kėbulo_tipas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `kėbulo_tipas` (
  `id_Kėbulo tipas` int NOT NULL,
  `name` varchar(11) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Kėbulo tipas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `kėbulo_tipas`
--

LOCK TABLES `kėbulo_tipas` WRITE;
/*!40000 ALTER TABLE `kėbulo_tipas` DISABLE KEYS */;
INSERT INTO `kėbulo_tipas` VALUES (1,'Hečbekas'),(2,'Kupė'),(3,'Kabrioletas'),(4,'Universalas'),(5,'Sedanas');
/*!40000 ALTER TABLE `kėbulo_tipas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `mokėjimas`
--

DROP TABLE IF EXISTS `mokėjimas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `mokėjimas` (
  `mokėjimo nr.` int NOT NULL,
  `suma` decimal(10,2) NOT NULL,
  `data` date NOT NULL,
  `mokėjimo būdas` int NOT NULL,
  `id_Mokėjimas` int NOT NULL AUTO_INCREMENT,
  `fk_Rezervacijaid_Rezervacija` int NOT NULL,
  `fk_Nuolaidos kodasid_Nuolaidos kodas` int DEFAULT NULL,
  PRIMARY KEY (`id_Mokėjimas`),
  KEY `fk_Mokėjimas_1` (`mokėjimo būdas`),
  KEY `fk_Mokėjimas_2` (`fk_Rezervacijaid_Rezervacija`),
  KEY `fk_Mokėjimas_3` (`fk_Nuolaidos kodasid_Nuolaidos kodas`),
  CONSTRAINT `fk_Mokėjimas_1` FOREIGN KEY (`mokėjimo būdas`) REFERENCES `mokėjimo_būdas` (`id_Mokėjimo būdas`),
  CONSTRAINT `fk_Mokėjimas_2` FOREIGN KEY (`fk_Rezervacijaid_Rezervacija`) REFERENCES `rezervacija` (`id_Rezervacija`),
  CONSTRAINT `fk_Mokėjimas_3` FOREIGN KEY (`fk_Nuolaidos kodasid_Nuolaidos kodas`) REFERENCES `nuolaidos_kodas` (`id_Nuolaidos kodas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `mokėjimas`
--

LOCK TABLES `mokėjimas` WRITE;
/*!40000 ALTER TABLE `mokėjimas` DISABLE KEYS */;
/*!40000 ALTER TABLE `mokėjimas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `mokėjimo_būdas`
--

DROP TABLE IF EXISTS `mokėjimo_būdas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `mokėjimo_būdas` (
  `id_Mokėjimo būdas` int NOT NULL,
  `name` varchar(17) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Mokėjimo būdas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `mokėjimo_būdas`
--

LOCK TABLES `mokėjimo_būdas` WRITE;
/*!40000 ALTER TABLE `mokėjimo_būdas` DISABLE KEYS */;
INSERT INTO `mokėjimo_būdas` VALUES (1,'el. bankininkystė'),(2,'google pay'),(3,'apple pay'),(4,'bankine kortele');
/*!40000 ALTER TABLE `mokėjimo_būdas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `naujienlaiškis`
--

DROP TABLE IF EXISTS `naujienlaiškis`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `naujienlaiškis` (
  `tema` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `data` date NOT NULL,
  `pavadinimas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tekstas` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `id_Naujienlaiškis` int NOT NULL AUTO_INCREMENT,
  `fk_Darbuotojasid_Darbuotojas` int NOT NULL,
  PRIMARY KEY (`id_Naujienlaiškis`),
  KEY `fk_Naujienlaiškis_1` (`fk_Darbuotojasid_Darbuotojas`),
  CONSTRAINT `fk_Naujienlaiškis_1` FOREIGN KEY (`fk_Darbuotojasid_Darbuotojas`) REFERENCES `darbuotojas` (`id_Darbuotojas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `naujienlaiškis`
--

LOCK TABLES `naujienlaiškis` WRITE;
/*!40000 ALTER TABLE `naujienlaiškis` DISABLE KEYS */;
/*!40000 ALTER TABLE `naujienlaiškis` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `nuolaidos_kodas`
--

DROP TABLE IF EXISTS `nuolaidos_kodas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `nuolaidos_kodas` (
  `kodas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `galiojimo pradžia` date NOT NULL,
  `galiojimo pabaiga` date NOT NULL,
  `aktyvus` tinyint(1) NOT NULL,
  `tipas` int NOT NULL,
  `id_Nuolaidos kodas` int NOT NULL AUTO_INCREMENT,
  `fk_Darbuotojasid_Darbuotojas` int NOT NULL,
  `nuolaidos dydis` decimal(10,2) DEFAULT NULL,
  `maksimalus panaudojimų skaičius` int DEFAULT NULL,
  PRIMARY KEY (`id_Nuolaidos kodas`),
  KEY `fk_Nuolaidos_kodas_1` (`tipas`),
  KEY `fk_Nuolaidos_kodas_2` (`fk_Darbuotojasid_Darbuotojas`),
  CONSTRAINT `fk_Nuolaidos_kodas_1` FOREIGN KEY (`tipas`) REFERENCES `nuolaidos_kodo_tipas` (`id_Nuolaidos kodo tipas`),
  CONSTRAINT `fk_Nuolaidos_kodas_2` FOREIGN KEY (`fk_Darbuotojasid_Darbuotojas`) REFERENCES `darbuotojas` (`id_Darbuotojas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `nuolaidos_kodas`
--

LOCK TABLES `nuolaidos_kodas` WRITE;
/*!40000 ALTER TABLE `nuolaidos_kodas` DISABLE KEYS */;
/*!40000 ALTER TABLE `nuolaidos_kodas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `nuolaidos_kodo_tipas`
--

DROP TABLE IF EXISTS `nuolaidos_kodo_tipas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `nuolaidos_kodo_tipas` (
  `id_Nuolaidos kodo tipas` int NOT NULL,
  `name` varchar(12) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Nuolaidos kodo tipas`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `nuolaidos_kodo_tipas`
--

LOCK TABLES `nuolaidos_kodo_tipas` WRITE;
/*!40000 ALTER TABLE `nuolaidos_kodo_tipas` DISABLE KEYS */;
INSERT INTO `nuolaidos_kodo_tipas` VALUES (1,'Vienkartinis'),(2,'Daugkartinis');
/*!40000 ALTER TABLE `nuolaidos_kodo_tipas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `paslauga`
--

DROP TABLE IF EXISTS `paslauga`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `paslauga` (
  `pavadinimas` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `kaina` decimal(10,2) NOT NULL,
  `id_Paslauga` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`id_Paslauga`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `paslauga`
--

LOCK TABLES `paslauga` WRITE;
/*!40000 ALTER TABLE `paslauga` DISABLE KEYS */;
/*!40000 ALTER TABLE `paslauga` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `pavarų_dėžė`
--

DROP TABLE IF EXISTS `pavarų_dėžė`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `pavarų_dėžė` (
  `id_Pavarų dėžė` int NOT NULL,
  `name` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Pavarų dėžė`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `pavarų_dėžė`
--

LOCK TABLES `pavarų_dėžė` WRITE;
/*!40000 ALTER TABLE `pavarų_dėžė` DISABLE KEYS */;
INSERT INTO `pavarų_dėžė` VALUES (1,'Automatinė'),(2,'Mechaninė');
/*!40000 ALTER TABLE `pavarų_dėžė` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rezervacija`
--

DROP TABLE IF EXISTS `rezervacija`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rezervacija` (
  `pradžia` date NOT NULL,
  `pabaiga` date NOT NULL,
  `bendra kaina` decimal(10,2) NOT NULL,
  `rezervacijos nr.` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `paėmimo vieta` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `grąžinimo vieta` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `būsena` int NOT NULL,
  `id_Rezervacija` int NOT NULL AUTO_INCREMENT,
  `fk_Klientasid_Klientas` int NOT NULL,
  `fk_Darbuotojasid_Darbuotojas` int NOT NULL,
  `fk_Automobilisid_Automobilis` int NOT NULL,
  PRIMARY KEY (`id_Rezervacija`),
  KEY `fk_Rezervacija_1` (`būsena`),
  KEY `fk_Rezervacija_2` (`fk_Klientasid_Klientas`),
  KEY `fk_Rezervacija_3` (`fk_Darbuotojasid_Darbuotojas`),
  KEY `fk_Rezervacija_4` (`fk_Automobilisid_Automobilis`),
  CONSTRAINT `fk_Rezervacija_1` FOREIGN KEY (`būsena`) REFERENCES `rezervacijos_būsena` (`id_Rezervacijos būsena`),
  CONSTRAINT `fk_Rezervacija_2` FOREIGN KEY (`fk_Klientasid_Klientas`) REFERENCES `klientas` (`id_Klientas`),
  CONSTRAINT `fk_Rezervacija_3` FOREIGN KEY (`fk_Darbuotojasid_Darbuotojas`) REFERENCES `darbuotojas` (`id_Darbuotojas`),
  CONSTRAINT `fk_Rezervacija_4` FOREIGN KEY (`fk_Automobilisid_Automobilis`) REFERENCES `automobilis` (`id_Automobilis`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rezervacija`
--

LOCK TABLES `rezervacija` WRITE;
/*!40000 ALTER TABLE `rezervacija` DISABLE KEYS */;
/*!40000 ALTER TABLE `rezervacija` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rezervacijos_būsena`
--

DROP TABLE IF EXISTS `rezervacijos_būsena`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rezervacijos_būsena` (
  `id_Rezervacijos būsena` int NOT NULL,
  `name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`id_Rezervacijos būsena`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rezervacijos_būsena`
--

LOCK TABLES `rezervacijos_būsena` WRITE;
/*!40000 ALTER TABLE `rezervacijos_būsena` DISABLE KEYS */;
INSERT INTO `rezervacijos_būsena` VALUES (1,'Rezervuota'),(2,'Vykdoma'),(3,'Įvykdyta'),(4,'Atšaukta'),(5,'Laukia apmokėjimo');
/*!40000 ALTER TABLE `rezervacijos_būsena` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rezervacijos_paslauga`
--

DROP TABLE IF EXISTS `rezervacijos_paslauga`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rezervacijos_paslauga` (
  `kiekis` int NOT NULL,
  `kaina` decimal(10,2) NOT NULL,
  `id_Rezervacijos paslauga` int NOT NULL AUTO_INCREMENT,
  `fk_Rezervacijaid_Rezervacija` int NOT NULL,
  `fk_Paslaugaid_Paslauga` int NOT NULL,
  PRIMARY KEY (`id_Rezervacijos paslauga`),
  KEY `fk_Rezervacijos_paslauga_1` (`fk_Rezervacijaid_Rezervacija`),
  KEY `fk_Rezervacijos_paslauga_2` (`fk_Paslaugaid_Paslauga`),
  CONSTRAINT `fk_Rezervacijos_paslauga_1` FOREIGN KEY (`fk_Rezervacijaid_Rezervacija`) REFERENCES `rezervacija` (`id_Rezervacija`),
  CONSTRAINT `fk_Rezervacijos_paslauga_2` FOREIGN KEY (`fk_Paslaugaid_Paslauga`) REFERENCES `paslauga` (`id_Paslauga`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rezervacijos_paslauga`
--

LOCK TABLES `rezervacijos_paslauga` WRITE;
/*!40000 ALTER TABLE `rezervacijos_paslauga` DISABLE KEYS */;
/*!40000 ALTER TABLE `rezervacijos_paslauga` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-02 19:22:42
