-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 02, 2025 at 09:51 AM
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
-- Database: `tnt_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `accounts_logs_tbl`
--

CREATE TABLE `accounts_logs_tbl` (
  `id` int(11) NOT NULL,
  `name` varchar(255) NOT NULL,
  `account_type` varchar(255) NOT NULL,
  `log_in_time` datetime NOT NULL,
  `log_out_time` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `accounts_logs_tbl`
--

INSERT INTO `accounts_logs_tbl` (`id`, `name`, `account_type`, `log_in_time`, `log_out_time`) VALUES
(1, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 11:46:01', '2025-11-02 11:46:18'),
(2, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 11:46:20', '2025-11-02 11:47:00'),
(3, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 11:47:00', '2025-11-02 13:59:48'),
(4, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 11:47:53', '2025-11-02 11:53:33'),
(5, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 11:53:33', '2025-11-02 11:57:45'),
(6, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 11:57:45', '2025-11-02 12:00:47'),
(7, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:00:47', '2025-11-02 12:03:08'),
(8, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:03:08', '2025-11-02 12:05:46'),
(9, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 12:04:23', '2025-11-02 12:11:48'),
(10, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:05:46', '2025-11-02 12:07:08'),
(11, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:07:08', '2025-11-02 12:16:10'),
(12, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 12:11:48', '2025-11-02 12:13:25'),
(13, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 12:13:25', '2025-11-02 12:15:05'),
(14, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 12:15:05', '2025-11-02 14:02:23'),
(15, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:16:10', '2025-11-02 12:19:30'),
(16, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 12:19:30', '2025-11-02 12:23:13'),
(17, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 13:46:16', '2025-11-02 13:55:45'),
(18, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 13:57:59', '2025-11-02 13:59:39'),
(19, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 13:59:48', '2025-11-02 14:00:39'),
(20, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 14:00:41', '2025-11-02 14:01:54'),
(21, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 14:02:23', '2025-11-02 14:03:36'),
(22, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 14:06:22', '2025-11-02 14:27:34'),
(23, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 14:28:26', '2025-11-02 14:28:57'),
(24, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 14:33:38', '2025-11-02 15:18:47'),
(25, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 15:18:47', '2025-11-02 15:38:03'),
(26, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 15:38:21', '2025-11-02 15:47:19'),
(27, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 15:47:31', '2025-11-02 15:50:49'),
(28, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 15:53:30', '2025-11-02 16:00:20'),
(29, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 16:00:34', '2025-11-02 16:02:55'),
(30, 'Andrei  Pantoja', 'ADMIN', '2025-11-02 16:02:55', '2025-11-02 16:06:21'),
(31, 'Sancho Jr Tenorio Pancho', 'SECRETARY', '2025-11-02 16:07:58', '2025-11-02 16:09:01'),
(32, 'CAPTAIN  KAPITAN', 'CAPTAIN', '2025-11-02 16:09:15', '2025-11-02 16:09:42');

-- --------------------------------------------------------

--
-- Table structure for table `accounts_tbl`
--

CREATE TABLE `accounts_tbl` (
  `uid` int(255) NOT NULL,
  `first_name` varchar(255) NOT NULL,
  `middle_name` varchar(255) NOT NULL,
  `last_name` varchar(255) NOT NULL,
  `contact_number` varchar(11) NOT NULL,
  `birthdate` date NOT NULL,
  `username` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `pin_code` char(255) DEFAULT NULL,
  `email` varchar(255) NOT NULL,
  `account_type` varchar(255) NOT NULL,
  `creation_date` datetime NOT NULL,
  `recovery_question` text NOT NULL,
  `recovery_answer` varchar(255) NOT NULL,
  `lockout_until` datetime DEFAULT NULL,
  `failed_attempts` int(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `accounts_tbl`
--

INSERT INTO `accounts_tbl` (`uid`, `first_name`, `middle_name`, `last_name`, `contact_number`, `birthdate`, `username`, `password`, `pin_code`, `email`, `account_type`, `creation_date`, `recovery_question`, `recovery_answer`, `lockout_until`, `failed_attempts`) VALUES
(1, 'Sancho Jr', 'Tenorio', 'Pancho', '09984074281', '2003-10-18', 'sectest', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', 'fb4931c01d1f899ddaaa7a3bffee6e8bf1c9de7199ee5b4e7bec1df92de12307', 'sanchojrtpancho@gmail.com', 'SECRETARY', '2025-08-28 21:31:00', 'Who is your favorite music artist?', 'a484215f0b6994bbabcd93fbe96037573335c31c6f8e4b5d76303dfcf79d0b15', NULL, 0),
(2, 'Andrei', '', 'Pantoja', '09984074281', '2003-10-18', 'admintest', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', '', 'test@email.com', 'ADMIN', '2025-09-09 16:06:46', '', '', NULL, 0),
(3, 'CAPTAIN', '', 'KAPITAN', '12312312312', '2003-09-29', 'captest', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', '', 'CAP@EMAIL.com', 'CAPTAIN', '2025-09-29 13:07:20', '', '', NULL, 0);

-- --------------------------------------------------------

--
-- Table structure for table `security_question_tbl`
--

CREATE TABLE `security_question_tbl` (
  `sec_question_id` int(255) NOT NULL,
  `sec_question` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `security_question_tbl`
--

INSERT INTO `security_question_tbl` (`sec_question_id`, `sec_question`) VALUES
(1, 'Who is your favorite music artist?');

-- --------------------------------------------------------

--
-- Table structure for table `sentiment_logs_tbl`
--

CREATE TABLE `sentiment_logs_tbl` (
  `id` int(255) NOT NULL,
  `sentiment_id` int(255) DEFAULT NULL,
  `user_id` int(255) NOT NULL,
  `name` varchar(255) NOT NULL,
  `account_type` varchar(255) NOT NULL,
  `changed_field` varchar(255) NOT NULL,
  `old_value` text NOT NULL,
  `new_value` text NOT NULL,
  `old_status` varchar(255) NOT NULL,
  `new_status` varchar(255) NOT NULL,
  `change_date` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sentiment_logs_tbl`
--

INSERT INTO `sentiment_logs_tbl` (`id`, `sentiment_id`, `user_id`, `name`, `account_type`, `changed_field`, `old_value`, `new_value`, `old_status`, `new_status`, `change_date`) VALUES
(1, 14, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'ACKNOWLEDGED', 'Approved', '2025-11-01 20:36:13'),
(2, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'Approved', 'SUBMITTED', '2025-11-01 20:40:22'),
(3, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'SUBMITTED', 'ACKNOWLEDGED', '2025-11-01 20:40:40'),
(4, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'ACKNOWLEDGED', 'SUBMITTED', '2025-11-01 20:40:49'),
(5, 14, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'SUBMITTED', 'Acknowledged', '2025-11-01 21:16:26'),
(8, NULL, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Deleted a sentiment: K', '', '', '', '', '2025-11-02 13:58:09'),
(9, NULL, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Deleted a sentiment: Waste Management', '', '', '', '', '2025-11-02 13:58:16'),
(10, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'SUBMITTED', 'Acknowledged', '2025-11-02 15:31:20'),
(11, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Acknowledged', 'Processing', '2025-11-02 15:32:01'),
(12, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Processing', 'Acknowledged', '2025-11-02 15:32:14'),
(13, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Acknowledged', 'Processing', '2025-11-02 15:33:27'),
(14, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:33:56'),
(15, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:33:56'),
(16, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:33:56'),
(17, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Processing', 'Denied', '2025-11-02 15:34:51'),
(18, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Denied', 'Redirected', '2025-11-02 15:35:12'),
(19, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Redirected', 'Processing', '2025-11-02 15:35:27'),
(20, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:35:31'),
(21, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Processing', 'Denied', '2025-11-02 15:36:00'),
(22, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Denied', 'Resolved', '2025-11-02 15:36:15'),
(23, 13, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'Resolved', 'Processing', '2025-11-02 15:36:33'),
(24, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:37:02'),
(25, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:37:19'),
(26, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:37:31'),
(27, 13, 1, 'Sancho Jr Pancho', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:37:41'),
(28, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'Acknowledged', 'APPROVED', '2025-11-02 15:39:37'),
(29, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'APPROVED', 'ACKNOWLEDGED', '2025-11-02 15:39:44'),
(30, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'ACKNOWLEDGED', 'SUBMITTED', '2025-11-02 15:40:11'),
(31, 14, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'Status', '', '', 'SUBMITTED', 'ACKNOWLEDGED', '2025-11-02 15:40:19'),
(32, 13, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:44:41'),
(33, 13, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:45:32'),
(34, 13, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'On Hold', '0', '1', '', '', '2025-11-02 15:46:53'),
(35, 13, 3, 'CAPTAIN KAPITAN', 'CAPTAIN', 'On Hold', '1', '0', '', '', '2025-11-02 15:47:07'),
(36, 8, 1, 'Sancho Jr Pancho', 'SECRETARY', 'Status', '', '', 'SUBMITTED', 'Acknowledged', '2025-11-02 15:48:15');

-- --------------------------------------------------------

--
-- Table structure for table `sentiment_tbl`
--

CREATE TABLE `sentiment_tbl` (
  `id` int(255) NOT NULL,
  `name` varchar(255) NOT NULL,
  `subdivision` varchar(255) NOT NULL,
  `address` varchar(255) NOT NULL,
  `contact_number` varchar(11) NOT NULL,
  `date` datetime NOT NULL,
  `category` varchar(255) NOT NULL,
  `subject` varchar(255) NOT NULL,
  `message` text NOT NULL,
  `ref_num` text NOT NULL,
  `status` varchar(255) NOT NULL,
  `on_hold` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sentiment_tbl`
--

INSERT INTO `sentiment_tbl` (`id`, `name`, `subdivision`, `address`, `contact_number`, `date`, `category`, `subject`, `message`, `ref_num`, `status`, `on_hold`) VALUES
(1, 'test', 'Harmony', 'test', '01111111111', '2025-10-16 10:06:11', 'FEEDBACK', 'test', 'test', 'MZN-2025-HAR-F001', 'ACKNOWLEDGED', 0),
(2, 'Arlie M. Juaquis', 'Harmony', 'BLK 45 LOT 50 CANADA STREET', '09668630193', '2025-10-16 10:43:58', 'FEEDBACK', 'Papuri kay Cap at kay Kag. Dennis Imperial at Kag. Caranto', 'Marqmi sila maganda proyekto ,\r\ngingampanan nila abg kanila tungkolin para sa brgy.', 'MZN-2025-HAR-F002', 'SUBMITTED', 0),
(3, 'Aizelle Mae Agustin', 'Harmony', 'blk 21 L55 Israel St., Brgy. Muzon South, CSJDM, Bulacan', '09957887863', '2025-10-16 11:24:27', 'COMPLAINT', 'Water Crisis, Crime Water', 'madalas maagang mawalan ng tubig, at madaling araw na kung magkaroon, madalas pa mahina, nakakapuyat, nakakaistorbo.', 'MZN-2025-HAR-C001', 'SUBMITTED', 0),
(4, 'PAULA LOUISSE A. MANALILI', 'Harmony', 'blk 21 lot 59 Israel St. Brgy Muzon HHH1 Sjdm Bul.', '09994655070', '2025-10-16 11:43:01', 'COMPLAINT', 'Maingay na Nag-iinuman', 'YUNG KAPIT BAHAY NAMIN NA NAGVIVIDEOKE NG LAGPAS 10PM', 'MZN-2025-HAR-C002', 'SUBMITTED', 0),
(5, 'Nelly B. Cortel', 'Melody Plains (M. Plains)', 'BLK 2A LOT 45 ZONE 1 BRGY MUZON SOUTH CSJDM', '09772119579', '2025-10-16 12:56:57', 'SUGGESTION', 'Improvement of our Subdivision', 'Sana masunod ang mga rules sa aming subdivision.\r\n\r\n', 'MZN-2025-MPM-S001', 'SUBMITTED', 0),
(6, 'bianca mae comedor', 'Melody Plains (M. Plains)', 'blk 16 lot 37 zone 2 csjdm', '09931341679', '2025-10-16 13:30:15', 'COMPLAINT', 'basura', 'matagal kuhain yung basurahan sa subd', 'MZN-2025-MPM-C001', 'SUBMITTED', 0),
(7, 'Jacquilyn S. Comedor', 'Melody Plains (M. Plains)', 'BLOCK 16 LOT 37 ZONE 2', '09931341679', '2025-10-16 13:35:48', 'FEEDBACK', 'Kalinisan at Street Lights', 'Noong unang lipat namin ay marumi ang kalsada at madilim ang daanan. Sa gate pa lang dati ay madilim na. Pero ngayon malinis at maliwanag na ang kalsada gabi man o umaga.', 'MZN-2025-MPM-F001', 'SUBMITTED', 0),
(8, 'Juanita P. Cupan', 'Pabahay Phase 2', 'BLOCK 31 LOT 13 SECTION 13 PHASE 2', '09485324161', '2025-10-16 15:04:22', 'FEEDBACK', 'Pakikipag-ugnayan ng mga kawani sa mga residente', 'Sila ay agad na sumasangguni sa pangangailangan o hinaing ng mga residente. Sila ay madaling lapitan.', 'MZN-2025-PP2-F001', 'Acknowledged', 0),
(9, 'Jonnith P. Cupan', 'Pabahay Phase 2', 'Block 31 Lot 13 Section 13', '09358813427', '2025-10-16 15:33:36', 'COMPLAINT', 'Noise Complaint at Nag-iinuman sa Kalsada', 'Sana kung mag-iinuman sa loob na lang ng bahay. Saka nakakaistorbo kasi \'yong ingay mga estudyanteng nag-o-online class. ', 'MZN-2025-PP2-C001', 'SUBMITTED', 0),
(10, 'Dexter James V. Labrador', 'Pabahay Phase 2', 'Blk 23 Lot 30 Ph 2', '09653015453', '2025-10-16 16:39:43', 'COMPLAINT', 'Basura', 'Matagal mangolekta ng basura sa area namen', 'MZN-2025-PP2-C002', 'SUBMITTED', 0),
(11, 'Joseph R. PACITES', 'Pabahay Phase 2', 'Blk 13 Lot 25 Ph 2', '09508126675', '2025-10-16 16:41:51', 'COMPLAINT', 'Tubig', 'Walang tubig sa area namin tuwing gabi', 'MZN-2025-PP2-C003', 'SUBMITTED', 0),
(12, 'justyn osicos', 'Pabahay Phase 2', 'blk 16 lot 4sec 16', '09453093644', '2025-10-16 16:45:02', 'COMPLAINT', 'hindi quick response', 'ginagawang service', 'MZN-2025-PP2-C004', 'SUBMITTED', 0),
(13, 'Rosalina C. Sioson', 'Pabahay Phase 2', 'Blk 2 Lot 9 Sec 14 Phase 2', '09508180368', '2025-10-16 17:14:29', 'SUGGESTION', 'pag implement ng kiosk na ito', 'gusto kong mapaganda ang ating barangay. para maging maayos at mas mapadali ang pag asikaso ng mga problema sa ating brgy.', 'MZN-2025-PP2-S001', 'Processing', 0),
(14, 'TISHA GAIL MONTIAGUE', 'Melody Plains (M. Plains)', 'B 25 L 18 ZONE 2', '09190064945', '2025-10-16 17:39:38', 'COMPLAINT', 'DRAINAGE DE CLOGGING', 'TAG ULAN NA NAG SASANHI NG BAHA SA MGA MABABABANG LUGAR OR KALYE', 'MZN-2025-MPM-C002', 'ACKNOWLEDGED', 0),
(38, 'Dsadsadsa', 'Lawang Pari', 'Adsadsa', '01233213213', '2025-11-02 14:30:39', 'COMPLAINT', '321321321321', '32321321321', 'MZN-2025-LP-C001', 'SUBMITTED', 0),
(39, '54455454', 'Pabahay 2000', '4554545454', '05445544545', '2025-11-02 14:32:29', 'COMPLAINT', '5445545454', '54455454', 'MZN-2025-P2-C001', 'SUBMITTED', 0);

-- --------------------------------------------------------

--
-- Table structure for table `subdivision_tbl`
--

CREATE TABLE `subdivision_tbl` (
  `subdivision_id` int(255) NOT NULL,
  `subdivision_name` varchar(255) NOT NULL,
  `guide_text` varchar(255) DEFAULT ''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `subdivision_tbl`
--

INSERT INTO `subdivision_tbl` (`subdivision_id`, `subdivision_name`, `guide_text`) VALUES
(1, 'Pabahay 2000', '[Blk X Lot X Ph X Sec X], [Barangay], [City], [Province]'),
(2, 'Harmony Hills 1', '[Blk X Lot X], [Street], [Barangay], [City], [Province]'),
(3, 'Melody Plains', '[Lot X Zone X], [Barangay], [City], [Province]'),
(4, 'Melody Heights', '[Blk X Lot X Phase X Sec X], [Barangay], [City], [Province]'),
(5, 'Gerona', '[Street], [Compound], [Barangay], [City], [Province]'),
(9, 'Tierra Benita', '[Blk X Lot X], [Barangay], [City], [Province]'),
(10, 'Alpas 1', '[Bldg. X Unit X Blk X Lot X], [Barangay], [City], [Province]'),
(11, 'lawang pari', 'dfdfdsfdfdffds');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `accounts_logs_tbl`
--
ALTER TABLE `accounts_logs_tbl`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `accounts_tbl`
--
ALTER TABLE `accounts_tbl`
  ADD PRIMARY KEY (`uid`);

--
-- Indexes for table `security_question_tbl`
--
ALTER TABLE `security_question_tbl`
  ADD PRIMARY KEY (`sec_question_id`);

--
-- Indexes for table `sentiment_logs_tbl`
--
ALTER TABLE `sentiment_logs_tbl`
  ADD PRIMARY KEY (`id`),
  ADD KEY `sentiment_id_foreignkey` (`sentiment_id`);

--
-- Indexes for table `sentiment_tbl`
--
ALTER TABLE `sentiment_tbl`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `subdivision_tbl`
--
ALTER TABLE `subdivision_tbl`
  ADD PRIMARY KEY (`subdivision_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `accounts_logs_tbl`
--
ALTER TABLE `accounts_logs_tbl`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=33;

--
-- AUTO_INCREMENT for table `accounts_tbl`
--
ALTER TABLE `accounts_tbl`
  MODIFY `uid` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `security_question_tbl`
--
ALTER TABLE `security_question_tbl`
  MODIFY `sec_question_id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `sentiment_logs_tbl`
--
ALTER TABLE `sentiment_logs_tbl`
  MODIFY `id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=37;

--
-- AUTO_INCREMENT for table `sentiment_tbl`
--
ALTER TABLE `sentiment_tbl`
  MODIFY `id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=40;

--
-- AUTO_INCREMENT for table `subdivision_tbl`
--
ALTER TABLE `subdivision_tbl`
  MODIFY `subdivision_id` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `sentiment_logs_tbl`
--
ALTER TABLE `sentiment_logs_tbl`
  ADD CONSTRAINT `sentiment_id_foreignkey` FOREIGN KEY (`sentiment_id`) REFERENCES `sentiment_tbl` (`id`) ON DELETE SET NULL;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
