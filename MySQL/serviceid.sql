-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1
-- Время создания: Мар 15 2024 г., 14:17
-- Версия сервера: 10.4.32-MariaDB
-- Версия PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `serviceid`
--

-- --------------------------------------------------------

--
-- Структура таблицы `emails`
--

CREATE TABLE `emails` (
  `id` int(11) NOT NULL,
  `email` varchar(256) NOT NULL,
  `link` varchar(256) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Дамп данных таблицы `emails`
--

INSERT INTO `emails` (`id`, `email`, `link`) VALUES
(1, 'danzardan@gmail.com', 'https://vk.com/danil'),
(2, 'daenchik@gmail.ru', 'https://vk.com/danildanil'),
(3, 'daenchik@gmail.ru', 'https://www.youtube.com/@danildanil'),
(4, 'm2011167@edu.misis.ru', 'https://vk.com/zardania'),
(5, 'm2011167@edu.misis.ru', 'https://t.me/zardania'),
(6, 'm2011167@edu.misis.ru', 'https://www.snapchat.com/add/zardania'),
(7, 'm2011167@edu.misis.ru', 'https://www.youtube.com/@zardania'),
(8, 'm2011167@edu.misis.ru', 'https://www.tiktok.com/@zardania'),
(9, 'm2011167@edu.misis.ru', 'https://dzen.ru/zardania'),
(10, 'm2011167@edu.misis.ru', 'https://zardania.blogspot.com'),
(11, 'm2011167@edu.misis.ru', 'https://zardania.wordpress.com'),
(12, 'm2011167@edu.misis.ru', 'https://www.twitch.tv/zardania'),
(13, 'm2011167@edu.misis.ru', 'https://vkplay.live/zardania'),
(14, 'm2011167@edu.misis.ru', 'https://nuum.ru/channel/zardania'),
(15, 'm2011167@edu.misis.ru', 'https://mykp.ru/zardania'),
(16, 'm2011167@edu.misis.ru', 'https://steamcommunity.com/id/zardania'),
(17, 'm2011167@edu.misis.ru', 'https://minecraftuuid.com/?search=zardania'),
(18, 'm2011167@edu.misis.ru', 'https://osu.ppy.sh/users/zardania'),
(19, 'm2011167@edu.misis.ru', 'https://en.wikipedia.org/wiki/Special:CentralAuth/zardania'),
(20, 'm2011167@edu.misis.ru', 'https://github.com/zardania'),
(21, 'm2011167@edu.misis.ru', 'https://trello.com/u/zardania/activity'),
(22, 'm2011167@edu.misis.ru', 'https://www.pinterest.com/zardania/'),
(23, 'm2011167@edu.misis.ru', 'https://imgur.com/user/zardania'),
(24, 'm2011167@edu.misis.ru', 'https://www.etsy.com/shop/zardania'),
(25, 'dan@zardan.com', 'https://vk.com/danil');

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `emails`
--
ALTER TABLE `emails`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `emails`
--
ALTER TABLE `emails`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=26;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
