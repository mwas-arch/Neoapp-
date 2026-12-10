IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120015356_InitialCreate', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [ApprovalStatus] int NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261120024353_AddEmployeeIdentity', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'PhoneNumber');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [AspNetUsers] ALTER COLUMN [PhoneNumber] nvarchar(450) NULL;

CREATE UNIQUE INDEX [IX_AspNetUsers_PhoneNumber] ON [AspNetUsers] ([PhoneNumber]) WHERE [PhoneNumber] IS NOT NULL AND [PhoneNumber] <> '';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261121195541_AddUniqueEmployeePhoneNumber', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Shops] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(450) NOT NULL,
    [PhysicalAddress] nvarchar(max) NOT NULL,
    [County] nvarchar(max) NOT NULL,
    [Town] nvarchar(max) NOT NULL,
    [Latitude] decimal(10,6) NOT NULL,
    [Longitude] decimal(10,6) NOT NULL,
    [ManagerName] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [UpdatedAtUtc] datetime2 NULL,
    CONSTRAINT [PK_Shops] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Shops_Code] ON [Shops] ([Code]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125095223_AddShops', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DailyShopRecords] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [BusinessDate] date NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [BulkWaterQuantity] decimal(18,3) NOT NULL,
    [MeterReading] decimal(18,3) NOT NULL,
    [CapsQuantity] decimal(18,3) NOT NULL,
    [BottledWaterQuantity] decimal(18,3) NOT NULL,
    [EmptyBottlesQuantity] decimal(18,3) NOT NULL,
    [ExpenseDescription] nvarchar(max) NOT NULL,
    [ExpenseAmount] decimal(18,2) NOT NULL,
    [PaybillSales] decimal(18,2) NOT NULL,
    [CashSales] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_DailyShopRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DailyShopRecords_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DailyShopRecords_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_DailyShopRecords_ShopId_BusinessDate] ON [DailyShopRecords] ([ShopId], [BusinessDate]);

CREATE INDEX [IX_DailyShopRecords_SubmittedByUserId] ON [DailyShopRecords] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129171930_AddDailyShopRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [StockReplenishmentRecords] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [BulkWaterLitres] decimal(18,3) NOT NULL,
    [BulkWaterBatchNumber] nvarchar(100) NULL,
    [BulkWaterBuyingPrice] decimal(18,2) NULL,
    [CapsQuantity] decimal(18,3) NOT NULL,
    [CapsBatchNumber] nvarchar(100) NULL,
    [CapsBuyingPrice] decimal(18,2) NULL,
    [BottledWaterQuantity] decimal(18,3) NOT NULL,
    [BottledWaterBatchNumber] nvarchar(100) NULL,
    [BottledWaterBuyingPrice] decimal(18,2) NULL,
    [EmptyBottlesQuantity] decimal(18,3) NOT NULL,
    [EmptyBottlesBatchNumber] nvarchar(100) NULL,
    [EmptyBottlesBuyingPrice] decimal(18,2) NULL,
    CONSTRAINT [PK_StockReplenishmentRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StockReplenishmentRecords_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockReplenishmentRecords_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_StockReplenishmentRecords_ShopId_SubmittedAtUtc] ON [StockReplenishmentRecords] ([ShopId], [SubmittedAtUtc]);

CREATE INDEX [IX_StockReplenishmentRecords_SubmittedByUserId] ON [StockReplenishmentRecords] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261205143058_AddStockReplenishmentRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StockReplenishmentRecords]') AND [c].[name] = N'BulkWaterBatchNumber');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [StockReplenishmentRecords] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [StockReplenishmentRecords] DROP COLUMN [BulkWaterBatchNumber];

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StockReplenishmentRecords]') AND [c].[name] = N'BulkWaterBuyingPrice');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [StockReplenishmentRecords] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [StockReplenishmentRecords] DROP COLUMN [BulkWaterBuyingPrice];

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[StockReplenishmentRecords]') AND [c].[name] = N'BulkWaterLitres');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [StockReplenishmentRecords] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [StockReplenishmentRecords] DROP COLUMN [BulkWaterLitres];

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DailyShopRecords]') AND [c].[name] = N'BulkWaterQuantity');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [DailyShopRecords] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [DailyShopRecords] DROP COLUMN [BulkWaterQuantity];

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DailyShopRecords]') AND [c].[name] = N'MeterReading');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [DailyShopRecords] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [DailyShopRecords] DROP COLUMN [MeterReading];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207094130_RemoveBulkWaterFromSystem', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [StockReplenishmentRecords] ADD [BottledWaterSellingPrice] decimal(18,2) NULL;

ALTER TABLE [StockReplenishmentRecords] ADD [CapsSellingPrice] decimal(18,2) NULL;

ALTER TABLE [StockReplenishmentRecords] ADD [EmptyBottlesSellingPrice] decimal(18,2) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207101231_AddStockReplenishmentSellingPrices', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [StockCountRecords] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [BusinessDate] date NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [CapsQuantity] decimal(18,3) NOT NULL,
    [BottledWaterQuantity] decimal(18,3) NOT NULL,
    [EmptyBottlesQuantity] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_StockCountRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StockCountRecords_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockCountRecords_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_StockCountRecords_ShopId_BusinessDate] ON [StockCountRecords] ([ShopId], [BusinessDate]);

CREATE INDEX [IX_StockCountRecords_SubmittedByUserId] ON [StockCountRecords] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207213724_AddStockCountRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DailyFinancialRecords] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [BusinessDate] date NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [ExpenseDescription] nvarchar(250) NOT NULL,
    [ExpenseAmount] decimal(18,2) NOT NULL,
    [PaybillSales] decimal(18,2) NOT NULL,
    [CashSales] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_DailyFinancialRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DailyFinancialRecords_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DailyFinancialRecords_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_DailyFinancialRecords_ShopId_BusinessDate] ON [DailyFinancialRecords] ([ShopId], [BusinessDate]);

CREATE INDEX [IX_DailyFinancialRecords_SubmittedByUserId] ON [DailyFinancialRecords] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261207215946_AddDailyFinancialRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [ShopInventoryBalances] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [Product] nvarchar(50) NOT NULL,
    [Quantity] decimal(18,3) NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [UpdatedAtUtc] datetime2 NULL,
    CONSTRAINT [PK_ShopInventoryBalances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ShopInventoryBalances_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_ShopInventoryBalances_ShopId_Product] ON [ShopInventoryBalances] ([ShopId], [Product]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261208091423_AddShopInventoryBalances', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [StockCountRecords] ADD [BottledWaterStockOut] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [StockCountRecords] ADD [CapsStockOut] decimal(18,3) NOT NULL DEFAULT 0.0;

ALTER TABLE [StockCountRecords] ADD [EmptyBottlesStockOut] decimal(18,3) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261208093844_AddStockOutToStockCountRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [StockOutEvents] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [StockCountRecordId] uniqueidentifier NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [BusinessDate] date NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [CapsQuantity] decimal(18,3) NOT NULL,
    [BottledWaterQuantity] decimal(18,3) NOT NULL,
    [EmptyBottlesQuantity] decimal(18,3) NOT NULL,
    CONSTRAINT [PK_StockOutEvents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StockOutEvents_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockOutEvents_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StockOutEvents_StockCountRecords_StockCountRecordId] FOREIGN KEY ([StockCountRecordId]) REFERENCES [StockCountRecords] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_StockOutEvents_ShopId_SubmittedAtUtc] ON [StockOutEvents] ([ShopId], [SubmittedAtUtc]);

CREATE INDEX [IX_StockOutEvents_StockCountRecordId] ON [StockOutEvents] ([StockCountRecordId]);

CREATE INDEX [IX_StockOutEvents_SubmittedByUserId] ON [StockOutEvents] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261208142659_AddStockOutEvents', N'10.0.12');

COMMIT;
GO

