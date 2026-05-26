-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Oct 04, 2025 at 05:35 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `stoke`
--
CREATE DATABASE IF NOT EXISTS `stoke` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `stoke`;

-- --------------------------------------------------------

--
-- Table structure for table `bill`
--

DROP TABLE IF EXISTS `bill`;
CREATE TABLE `bill` (
  `id` varchar(100) NOT NULL,
  `name` varchar(100) NOT NULL,
  `price` int(100) NOT NULL,
  `quantity` int(100) NOT NULL,
  `total` int(100) NOT NULL,
  `paid` int(100) NOT NULL,
  `balance` int(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bill`
--

INSERT INTO `bill` (`id`, `name`, `price`, `quantity`, `total`, `paid`, `balance`) VALUES
('0', 'Keeri samba 5kg', 1200, 10, 12000, 0, 0),
('mlk2', 'Raththi 400g', 1200, 10, 12000, 0, 0),
('rice2', 'Basmathi 5kg', 1400, 10, 14000, 0, 0),
('rice1', 'Keeri samba 5kg', 1250, 10, 12500, 13000, 500),
('mlk1', 'Anchor 400g', 1200, 10, 12000, 0, 0),
('mlk2', 'Raththi 400g', 1150, 10, 11500, 12000, 500),
('rice1', 'Keeri samba 5kg', 1000, 2, 2000, 3000, 1000),
('rice1', 'Keeri samba 5kg', 1000, 1, 1000, 2500, 1500),
('rice1', 'Keeri samba 5kg', 1000, 1, 1000, 2000, 1000),
('rice1', 'Keeri samba 5kg', 1240, 5, 6200, 7000, 800),
('rice1', 'Keeri samba 5kg', 1240, 5, 6200, 7000, 800);

-- --------------------------------------------------------

--
-- Table structure for table `debtors`
--

DROP TABLE IF EXISTS `debtors`;
CREATE TABLE `debtors` (
  `name` varchar(100) NOT NULL,
  `dcode` varchar(100) NOT NULL,
  `icode` varchar(100) NOT NULL,
  `price` int(100) NOT NULL,
  `quantity` int(100) NOT NULL,
  `total` int(100) NOT NULL,
  `date` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `debtors`
--

INSERT INTO `debtors` (`name`, `dcode`, `icode`, `price`, `quantity`, `total`, `date`) VALUES
('Sithum', 'db01', 'rice1', 1350, 10, 13500, '2025-09-29 09:59:23'),
('Nadun', 'db02', 'rice2', 1200, 12, 14400, '2025-09-29 10:02:21'),
('Denith', 'db03', 'mlk1', 1220, 8, 9760, '2025-09-29 10:03:45'),
('dinithi', 'db04', 'mlk2', 1250, 12, 15000, '2025-09-29 10:05:57'),
('sugath', 'db05', 'mlk1', 1500, 10, 15000, '2025-09-29 12:09:19');

-- --------------------------------------------------------

--
-- Table structure for table `debt_price`
--

DROP TABLE IF EXISTS `debt_price`;
CREATE TABLE `debt_price` (
  `name` varchar(100) NOT NULL,
  `dcode` varchar(100) NOT NULL,
  `payment` int(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `debt_price`
--

INSERT INTO `debt_price` (`name`, `dcode`, `payment`) VALUES
('Sithum', 'db01', 13500),
('Nadun', 'db02', 14400),
('Denith', 'db03', 9760),
('dinithi', 'db04', 15000),
('sugath', 'db05', 15000);

-- --------------------------------------------------------

--
-- Table structure for table `employees`
--

DROP TABLE IF EXISTS `employees`;
CREATE TABLE `employees` (
  `id` int(11) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `role` enum('Admin','Manager','Staff') DEFAULT 'Staff',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `items`
--

DROP TABLE IF EXISTS `items`;
CREATE TABLE `items` (
  `name` varchar(100) NOT NULL,
  `code` varchar(100) NOT NULL,
  `category` varchar(100) NOT NULL,
  `qua` int(100) NOT NULL,
  `uprice` int(100) NOT NULL,
  `date` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `items`
--

INSERT INTO `items` (`name`, `code`, `category`, `qua`, `uprice`, `date`) VALUES
('Anchor 400g', 'mlk1', 'Milk powder', 100, 1150, '2025-09-29 09:35:47'),
('Raththi 400g', 'mlk2', 'Milk powder', 100, 1050, '2025-09-29 09:36:28'),
('Keeri samba 5kg', 'rice1', 'Rice', 250, 1400, '2025-09-29 09:38:15'),
('Basmathi 5kg', 'rice2', 'Rice', 270, 2700, '2025-09-29 09:38:54'),
('Kekulu 5kg', 'rice3', 'Rice', 150, 950, '2025-09-29 09:40:04'),
('White Sugar 1kg', 'sugar1', 'Sugar', 55, 320, '2025-09-29 09:41:00'),
('Brown Sugar 1kg', 'sugar2', 'Sugar', 60, 345, '2025-09-29 09:41:35'),
('bread flour 1kg', 'flour1', 'Flour', 40, 330, '2025-09-29 09:42:49'),
('Rice flour 1kg', 'flour2', 'Flour', 75, 240, '2025-09-29 10:08:07');

-- --------------------------------------------------------

--
-- Table structure for table `stokein`
--

DROP TABLE IF EXISTS `stokein`;
CREATE TABLE `stokein` (
  `id` varchar(100) NOT NULL,
  `itemname` varchar(100) NOT NULL,
  `quantity` int(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `stokein`
--

INSERT INTO `stokein` (`id`, `itemname`, `quantity`) VALUES
('mlk1', 'Anchor 400g', 102),
('mlk2', 'Raththi 400g', 78),
('rice1', 'Keeri samba 5kg', 196),
('rice2', 'Basmathi 5kg', 258),
('rice3', 'Kekulu 5kg', 150),
('sugar1', 'White Sugar 1kg', 55),
('sugar2', 'Brown Sugar 1kg', 60),
('flour1', 'bread flour 1kg', 40),
('flour2', 'Rice flour 1kg', 75);

--
-- Indexes for dumped tables
--

--
-- Indexes for table `employees`
--
ALTER TABLE `employees`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `employees`
--
ALTER TABLE `employees`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
