BEGIN TRANSACTION;
CREATE TABLE [DispensedWaterRecords] (
    [Id] uniqueidentifier NOT NULL,
    [ShopId] uniqueidentifier NOT NULL,
    [BusinessDate] date NOT NULL,
    [SubmittedByUserId] nvarchar(450) NOT NULL,
    [SubmittedAtUtc] datetime2 NOT NULL,
    [PreviousMeterReadingLitres] decimal(18,3) NULL,
    [CurrentMeterReadingLitres] decimal(18,3) NOT NULL,
    [DispensedWaterLitres] decimal(18,3) NOT NULL,
    [IsNewMeter] bit NOT NULL,
    CONSTRAINT [PK_DispensedWaterRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DispensedWaterRecords_AspNetUsers_SubmittedByUserId] FOREIGN KEY ([SubmittedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DispensedWaterRecords_Shops_ShopId] FOREIGN KEY ([ShopId]) REFERENCES [Shops] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_DispensedWaterRecords_ShopId_BusinessDate] ON [DispensedWaterRecords] ([ShopId], [BusinessDate]);

CREATE INDEX [IX_DispensedWaterRecords_SubmittedByUserId] ON [DispensedWaterRecords] ([SubmittedByUserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261213123650_AddDispensedWaterRecords', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [DispensedWaterFinancialRecords] (
    [Id] uniqueidentifier NOT NULL,
    [DispensedWaterRecordId] uniqueidentifier NOT NULL,
    [LitresSold] decimal(18,3) NOT NULL,
    [BuyingPricePerLitre] decimal(18,2) NOT NULL,
    [SellingPricePerLitre] decimal(18,2) NOT NULL,
    [TotalCost] decimal(18,2) NOT NULL,
    [TotalRevenue] decimal(18,2) NOT NULL,
    [GrossProfit] decimal(18,2) NOT NULL,
    [CalculatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_DispensedWaterFinancialRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DispensedWaterFinancialRecords_DispensedWaterRecords_DispensedWaterRecordId] FOREIGN KEY ([DispensedWaterRecordId]) REFERENCES [DispensedWaterRecords] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [DispensedWaterPriceSchedules] (
    [Id] uniqueidentifier NOT NULL,
    [BuyingPricePerLitre] decimal(18,2) NOT NULL,
    [SellingPricePerLitre] decimal(18,2) NOT NULL,
    [EffectiveFrom] date NOT NULL,
    [EffectiveTo] date NULL,
    [CreatedByUserId] nvarchar(450) NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_DispensedWaterPriceSchedules] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DispensedWaterPriceSchedules_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_DispensedWaterFinancialRecords_DispensedWaterRecordId] ON [DispensedWaterFinancialRecords] ([DispensedWaterRecordId]);

CREATE INDEX [IX_DispensedWaterPriceSchedules_CreatedByUserId] ON [DispensedWaterPriceSchedules] ([CreatedByUserId]);

CREATE UNIQUE INDEX [IX_DispensedWaterPriceSchedules_EffectiveFrom] ON [DispensedWaterPriceSchedules] ([EffectiveFrom]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261213164325_AddDispensedWaterPricingAndFinancialRecords', N'10.0.12');

COMMIT;
GO

