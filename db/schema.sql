-- Демонстрационные пользователи. Логины admin1, manager4, client7. Пароль Demo-Shoes-2026.
-- ООО «Обувь». Для установки выполните весь скрипт в SSMS.
-- Для заказа 7 вместо несуществующего 30.02.2025 принят последний день февраля.
USE master;
GO
IF DB_ID(N'UP0104_Podzhigaylo_Shoes') IS NULL
    CREATE DATABASE [UP0104_Podzhigaylo_Shoes];
GO
USE [UP0104_Podzhigaylo_Shoes];
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
IF DB_NAME() <> N'UP0104_Podzhigaylo_Shoes' OR OBJECT_ID(N'dbo.Product') IS NOT NULL
    THROW 51000, N'Для установки нужна пустая база магазина.', 1;
BEGIN TRANSACTION;

CREATE TABLE dbo.[Category] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(250) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Supplier] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(250) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Manufacturer] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(250) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Role] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Status] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Name] nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.[OrderPickUpPoint] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Address] nvarchar(max) NOT NULL
);

CREATE TABLE dbo.[User] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [RoleID] int NOT NULL REFERENCES dbo.[Role](ID),
    [Name] nvarchar(250) NOT NULL,
    [Login] nvarchar(250) NOT NULL UNIQUE,
    [Password] nvarchar(150) NOT NULL
);

CREATE TABLE dbo.[Product] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [Article] nvarchar(20) NOT NULL UNIQUE,
    [Name] nvarchar(250) NOT NULL,
    [UnitOfMeasurement] nvarchar(5) NOT NULL,
    [Price] decimal(18,2) NOT NULL CHECK (Price >= 0),
    [SupplierID] int NOT NULL REFERENCES dbo.Supplier(ID),
    [ManufacturerID] int NOT NULL REFERENCES dbo.Manufacturer(ID),
    [CategoryID] int NOT NULL REFERENCES dbo.Category(ID),
    [Discount] int NOT NULL CHECK (Discount BETWEEN 0 AND 100),
    [SizeRange] nvarchar(20) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Photo] nvarchar(150) NULL
);

CREATE TABLE dbo.[ProductSize] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [ProductID] int NOT NULL REFERENCES dbo.Product(ID) ON DELETE CASCADE,
    [ShoeSize] int NOT NULL CHECK (ShoeSize > 0),
    [Quantity] int NOT NULL CHECK (Quantity >= 0),
    UNIQUE (ProductID, ShoeSize)
);

CREATE TABLE dbo.[Order] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [OrderDate] date NOT NULL,
    [DeliveryDate] date NULL,
    [OrderPickupPointID] int NOT NULL REFERENCES dbo.OrderPickUpPoint(ID),
    [ClientID] int NOT NULL REFERENCES dbo.[User](ID),
    [PickUpCode] nvarchar(50) NOT NULL,
    [StatusID] int NOT NULL REFERENCES dbo.[Status](ID),
    CHECK (DeliveryDate >= OrderDate)
);

CREATE TABLE dbo.[OrderProduct] (
    [ID] int IDENTITY(1,1) PRIMARY KEY,
    [OrderID] int NOT NULL REFERENCES dbo.[Order](ID) ON DELETE CASCADE,
    [ProductID] int NOT NULL REFERENCES dbo.Product(ID),
    [ProductCount] int NOT NULL CHECK (ProductCount > 0),
    UNIQUE (OrderID, ProductID)
);

SET IDENTITY_INSERT dbo.[Category] ON;
INSERT dbo.[Category] ([ID], [Name]) VALUES
    (1, N'Женская обувь'),
    (2, N'Мужская обувь');
SET IDENTITY_INSERT dbo.[Category] OFF;

SET IDENTITY_INSERT dbo.[Supplier] ON;
INSERT dbo.[Supplier] ([ID], [Name]) VALUES
    (1, N'Kari'),
    (2, N'Обувь для вас');
SET IDENTITY_INSERT dbo.[Supplier] OFF;

SET IDENTITY_INSERT dbo.[Manufacturer] ON;
INSERT dbo.[Manufacturer] ([ID], [Name]) VALUES
    (1, N'Kari'),
    (2, N'Marco Tozzi'),
    (3, N'Рос'),
    (4, N'Rieker'),
    (5, N'Alessio Nesca'),
    (6, N'CROSBY');
SET IDENTITY_INSERT dbo.[Manufacturer] OFF;

SET IDENTITY_INSERT dbo.[Role] ON;
INSERT dbo.[Role] ([ID], [Name]) VALUES
    (1, N'Гость'),
    (2, N'Авторизованный клиент'),
    (3, N'Менеджер'),
    (4, N'Администратор');
SET IDENTITY_INSERT dbo.[Role] OFF;

SET IDENTITY_INSERT dbo.[Status] ON;
INSERT dbo.[Status] ([ID], [Name]) VALUES
    (1, N'Новый'),
    (2, N'Завершен');
SET IDENTITY_INSERT dbo.[Status] OFF;

SET IDENTITY_INSERT dbo.[OrderPickUpPoint] ON;
INSERT dbo.[OrderPickUpPoint] ([ID], [Address]) VALUES
    (1, N'420151, г. Лесной, ул. Вишневая, 32'),
    (2, N'125061, г. Лесной, ул. Подгорная, 8'),
    (3, N'630370, г. Лесной, ул. Шоссейная, 24'),
    (4, N'400562, г. Лесной, ул. Зеленая, 32'),
    (5, N'614510, г. Лесной, ул. Маяковского, 47'),
    (6, N'410542, г. Лесной, ул. Светлая, 46'),
    (7, N'620839, г. Лесной, ул. Цветочная, 8'),
    (8, N'443890, г. Лесной, ул. Коммунистическая, 1'),
    (9, N'603379, г. Лесной, ул. Спортивная, 46'),
    (10, N'603721, г. Лесной, ул. Гоголя, 41'),
    (11, N'410172, г. Лесной, ул. Северная, 13'),
    (12, N'614611, г. Лесной, ул. Молодежная, 50'),
    (13, N'454311, г.Лесной, ул. Новая, 19'),
    (14, N'660007, г.Лесной, ул. Октябрьская, 19'),
    (15, N'603036, г. Лесной, ул. Садовая, 4'),
    (16, N'394060, г.Лесной, ул. Фрунзе, 43'),
    (17, N'410661, г. Лесной, ул. Школьная, 50'),
    (18, N'625590, г. Лесной, ул. Коммунистическая, 20'),
    (19, N'625683, г. Лесной, ул. 8 Марта'),
    (20, N'450983, г.Лесной, ул. Комсомольская, 26'),
    (21, N'394782, г. Лесной, ул. Чехова, 3'),
    (22, N'603002, г. Лесной, ул. Дзержинского, 28'),
    (23, N'450558, г. Лесной, ул. Набережная, 30'),
    (24, N'344288, г. Лесной, ул. Чехова, 1'),
    (25, N'614164, г.Лесной,  ул. Степная, 30'),
    (26, N'394242, г. Лесной, ул. Коммунистическая, 43'),
    (27, N'660540, г. Лесной, ул. Солнечная, 25'),
    (28, N'125837, г. Лесной, ул. Шоссейная, 40'),
    (29, N'125703, г. Лесной, ул. Партизанская, 49'),
    (30, N'625283, г. Лесной, ул. Победы, 46'),
    (31, N'614753, г. Лесной, ул. Полевая, 35'),
    (32, N'426030, г. Лесной, ул. Маяковского, 44'),
    (33, N'450375, г. Лесной ул. Клубная, 44'),
    (34, N'625560, г. Лесной, ул. Некрасова, 12'),
    (35, N'630201, г. Лесной, ул. Комсомольская, 17'),
    (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT dbo.[OrderPickUpPoint] OFF;

SET IDENTITY_INSERT dbo.[User] ON;
INSERT dbo.[User] ([ID], [RoleID], [Name], [Login], [Password]) VALUES
    (1, 4, N'Александров Алексей Игоревич', N'admin1', N'19cf7f41ffb6cf2376c59fef5af2a995c254a2d459013cd56c69259bf4759778c9fd70a74e54decd3a57c0d58be60418'),
    (2, 4, N'Петрова Анна Ильинична', N'admin2', N'390c1193ac5617130c4007b7bd0cc2c3898712717fcd10272492b912412e47f5227359951cb965ea88ddde69787683fe'),
    (3, 4, N'Котов Максим Олегович', N'admin3', N'a65a7cf63ab79512c1cfb08dbf7de59dddc9e29a213dc831eb68ab45f475a5e1576cf2243c1ec6fa486dbb2774551737'),
    (4, 3, N'Смирнова Елена Андреевна', N'manager4', N'c7dc25bd2de6433df55f8eac4d5abbbec23c0588df9d83b0d11ba9740b76ca681142bbc5327b6577d89f2c6c2432ef16'),
    (5, 3, N'Орлов Михаил Петрович', N'manager5', N'ad28ddb71e83982943efa64b80a11c4f48a885a61b02d761915a18736905c04a42010aca2e01da2ea5e527ae7f6d2a7c'),
    (6, 3, N'Попов Пётр Михайлович', N'manager6', N'ad52f6b005920e6133ce95e7bb5c662db171feb441c7a950b5863eef730cb1877a42d55dc92d17995ea1ff3cb7f92ef9'),
    (7, 2, N'Иванова Ольга Олеговна', N'client7', N'20c29c311ea73967929e0e9e38a2bf1920f7d40c2b5d3abc4915f5936e9958b361328a070e0f284b07be8a15c30661a3'),
    (8, 2, N'Егоров Иван Романович', N'client8', N'b4a041ae09a43fb9ba6c2ff17dc26c354c22f152c635d245d0a0c3ea7535922bf7dd25eae34f337aec536bb120caaef2'),
    (9, 2, N'Павлов Алексей Юрьевич', N'client9', N'508a1611bc516274c389a8387cbf663f5b200a81d768a30bf67ad62788618dba80856c1ed69e4937cc97575402248502'),
    (10, 2, N'Лебедева Вера Павловна', N'client10', N'a84402745580dfdf1f208cd183a2b97893e1101fd8981800bf65647e24727300b2fe7939f89a3d13a854071398d69395');
SET IDENTITY_INSERT dbo.[User] OFF;

SET IDENTITY_INSERT dbo.[Product] ON;
INSERT dbo.[Product] ([ID], [Article], [Name], [UnitOfMeasurement], [Price], [SupplierID], [ManufacturerID], [CategoryID], [Discount], [SizeRange], [Description], [Photo]) VALUES
    (1, N'А112Т4', N'Ботинки', N'шт.', 4990, 1, 1, 1, 3, N'36-41', N'Женские Ботинки демисезонные kari', N'images/1.png'),
    (2, N'F635R4', N'Ботинки', N'шт.', 3244, 2, 2, 1, 2, N'36-41', N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'images/2.png'),
    (3, N'H782T5', N'Туфли', N'шт.', 4499, 1, 1, 2, 4, N'40-45', N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'images/3.png'),
    (4, N'G783F5', N'Ботинки', N'шт.', 5900, 1, 3, 2, 2, N'40-45', N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'images/4.png'),
    (5, N'J384T6', N'Ботинки', N'шт.', 3800, 2, 4, 2, 2, N'40-45', N'B3430/14 Полуботинки мужские Rieker', N'images/5.png'),
    (6, N'D572U8', N'Кроссовки', N'шт.', 4100, 2, 3, 2, 3, N'40-45', N'129615-4 Кроссовки мужские', N'images/6.png'),
    (7, N'F572H7', N'Туфли', N'шт.', 2700, 1, 2, 1, 2, N'36-41', N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'images/7.png'),
    (8, N'D329H3', N'Полуботинки', N'шт.', 1890, 2, 5, 1, 4, N'36-41', N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'images/8.png'),
    (9, N'B320R5', N'Туфли', N'шт.', 4300, 1, 4, 1, 2, N'36-41', N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'images/9.jpg'),
    (10, N'G432E4', N'Туфли', N'шт.', 2800, 1, 1, 1, 3, N'36-41', N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'images/10.jpg'),
    (11, N'S213E3', N'Полуботинки', N'шт.', 2156, 2, 6, 2, 3, N'40-45', N'407700/01-01 Полуботинки мужские CROSBY', NULL),
    (12, N'E482R4', N'Полуботинки', N'шт.', 1800, 1, 1, 1, 2, N'36-41', N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL),
    (13, N'S634B5', N'Кеды', N'шт.', 5500, 2, 6, 2, 3, N'40-45', N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL),
    (14, N'K345R4', N'Полуботинки', N'шт.', 2100, 2, 6, 2, 2, N'40-45', N'407700/01-02 Полуботинки мужские CROSBY', NULL),
    (15, N'O754F4', N'Туфли', N'шт.', 5400, 2, 4, 1, 4, N'36-41', N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL),
    (16, N'G531F4', N'Ботинки', N'шт.', 6600, 1, 1, 1, 12, N'36-41', N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL),
    (17, N'J542F5', N'Тапочки', N'шт.', 500, 1, 1, 2, 13, N'40-45', N'Тапочки мужские Арт.70701-55-67син р.41', NULL),
    (18, N'B431R5', N'Ботинки', N'шт.', 2700, 2, 4, 2, 2, N'40-45', N'Мужские кожаные ботинки/мужские ботинки', NULL),
    (19, N'P764G4', N'Туфли', N'шт.', 6800, 1, 6, 1, 15, N'36-41', N'Туфли женские, ARGO, размер 38', N'images/11.png'),
    (20, N'C436G5', N'Ботинки', N'шт.', 10200, 1, 5, 1, 15, N'36-41', N'Ботинки женские, ARGO, размер 40', NULL),
    (21, N'F427R5', N'Ботинки', N'шт.', 11800, 2, 4, 1, 15, N'36-41', N'Ботинки на молнии с декоративной пряжкой FRAU', NULL),
    (22, N'N457T5', N'Полуботинки', N'шт.', 4600, 1, 6, 1, 3, N'36-41', N'Полуботинки Ботинки черные зимние, мех', NULL),
    (23, N'D364R4', N'Туфли', N'шт.', 12400, 1, 1, 1, 16, N'36-41', N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL),
    (24, N'S326R5', N'Тапочки', N'шт.', 9900, 2, 6, 2, 17, N'40-45', N'Мужские кожаные тапочки "Профиль С.Дали"', NULL),
    (25, N'L754R4', N'Полуботинки', N'шт.', 1700, 1, 1, 1, 2, N'36-41', N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL),
    (26, N'M542T5', N'Кроссовки', N'шт.', 2800, 2, 4, 2, 18, N'40-45', N'Кроссовки мужские TOFA', NULL),
    (27, N'D268G5', N'Туфли', N'шт.', 4399, 2, 4, 1, 3, N'36-41', N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL),
    (28, N'T324F5', N'Сапоги', N'шт.', 4699, 1, 6, 1, 2, N'36-41', N'Сапоги замша Цвет: синий', N'images/12.png'),
    (29, N'K358H6', N'Тапочки', N'шт.', 599, 1, 4, 2, 20, N'40-45', N'Тапочки мужские син р.41', NULL),
    (30, N'H535R5', N'Ботинки', N'шт.', 2300, 2, 4, 1, 2, N'36-41', N'Женские Ботинки демисезонные', NULL);
SET IDENTITY_INSERT dbo.[Product] OFF;

SET IDENTITY_INSERT dbo.[ProductSize] ON;
INSERT dbo.[ProductSize] ([ID], [ProductID], [ShoeSize], [Quantity]) VALUES
    (1, 1, 37, 2),
    (2, 1, 38, 4),
    (3, 2, 38, 5),
    (4, 2, 39, 8),
    (5, 3, 42, 2),
    (6, 3, 43, 3),
    (7, 4, 41, 3),
    (8, 4, 42, 5),
    (9, 5, 42, 6),
    (10, 5, 43, 10),
    (11, 6, 41, 2),
    (12, 6, 44, 4),
    (13, 7, 38, 6),
    (14, 7, 39, 8),
    (15, 8, 37, 4),
    (16, 9, 40, 2),
    (17, 9, 41, 4),
    (18, 10, 37, 10),
    (19, 10, 38, 5),
    (20, 11, 41, 3),
    (21, 11, 42, 3),
    (22, 12, 40, 6),
    (23, 12, 41, 8),
    (24, 13, 42, 0),
    (25, 14, 43, 3),
    (26, 15, 37, 9),
    (27, 15, 38, 9),
    (28, 16, 38, 4),
    (29, 16, 39, 5),
    (30, 17, 41, 0),
    (31, 18, 42, 5),
    (32, 19, 38, 10),
    (33, 19, 39, 5),
    (34, 20, 39, 4),
    (35, 20, 40, 5),
    (36, 21, 37, 5),
    (37, 21, 38, 6),
    (38, 22, 38, 6),
    (39, 22, 39, 7),
    (40, 23, 37, 5),
    (41, 24, 42, 7),
    (42, 24, 43, 8),
    (43, 25, 38, 7),
    (44, 26, 42, 3),
    (45, 27, 36, 6),
    (46, 27, 37, 6),
    (47, 28, 38, 5),
    (48, 29, 41, 2),
    (49, 30, 37, 3),
    (50, 30, 38, 4);
SET IDENTITY_INSERT dbo.[ProductSize] OFF;

SET IDENTITY_INSERT dbo.[Order] ON;
INSERT dbo.[Order] ([ID], [OrderDate], [DeliveryDate], [OrderPickupPointID], [ClientID], [PickUpCode], [StatusID]) VALUES
    (1, N'20250227', N'20250420', 1, 4, N'901', 2),
    (2, N'20220928', N'20250421', 11, 1, N'902', 2),
    (3, N'20250321', N'20250422', 2, 2, N'903', 2),
    (4, N'20250220', N'20250423', 11, 3, N'904', 2),
    (5, N'20250317', N'20250424', 2, 4, N'905', 2),
    (6, N'20250301', N'20250425', 15, 1, N'906', 2),
    (7, N'20250228', N'20250426', 3, 2, N'907', 2),
    (8, N'20250331', N'20250427', 19, 3, N'908', 1),
    (9, N'20250402', N'20250428', 5, 4, N'909', 1),
    (10, N'20250403', N'20250429', 19, 4, N'910', 1);
SET IDENTITY_INSERT dbo.[Order] OFF;

SET IDENTITY_INSERT dbo.[OrderProduct] ON;
INSERT dbo.[OrderProduct] ([ID], [OrderID], [ProductID], [ProductCount]) VALUES
    (1, 1, 1, 2),
    (2, 1, 2, 2),
    (3, 2, 3, 1),
    (4, 2, 4, 1),
    (5, 3, 5, 10),
    (6, 3, 6, 10),
    (7, 4, 7, 5),
    (8, 4, 8, 4),
    (9, 5, 1, 2),
    (10, 5, 2, 2),
    (11, 6, 3, 1),
    (12, 6, 4, 1),
    (13, 7, 5, 10),
    (14, 7, 6, 10),
    (15, 8, 7, 5),
    (16, 8, 8, 4),
    (17, 9, 9, 5),
    (18, 9, 10, 1),
    (19, 10, 11, 5),
    (20, 10, 12, 5);
SET IDENTITY_INSERT dbo.[OrderProduct] OFF;

COMMIT TRANSACTION;
GO
