-- ============================================================
-- Cuidados do Leléo — script de criação do banco de dados
-- Gerado a partir das migrations do EF Core (dotnet ef migrations script)
-- Idempotente: pode ser executado várias vezes sem duplicar objetos.
-- ============================================================

IF DB_ID(N'CuidadosLeo') IS NULL
BEGIN
    CREATE DATABASE [CuidadosLeo];
END;
GO

USE [CuidadosLeo];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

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
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Configuracoes] (
        [Id] int NOT NULL IDENTITY,
        [FcBombinha] int NOT NULL,
        [FcOxigenio] int NOT NULL,
        [Spo2Alvo] int NOT NULL,
        [HoraDeitar] time NOT NULL,
        [EdredomIntervaloDias] int NOT NULL,
        [Notificacoes] bit NOT NULL,
        [AtualizadoEm] datetime2 NOT NULL,
        CONSTRAINT [PK_Configuracoes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Cuidadoras] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(120) NOT NULL,
        [CriadoEm] datetime2 NOT NULL,
        CONSTRAINT [PK_Cuidadoras] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Higienes] (
        [Id] int NOT NULL IDENTITY,
        [EdredomUltimaLavagem] datetime2 NULL,
        [RegistradoPor] nvarchar(max) NULL,
        CONSTRAINT [PK_Higienes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [MochilaItens] (
        [Id] int NOT NULL IDENTITY,
        [ItemCodigo] nvarchar(450) NULL,
        [Nome] nvarchar(max) NOT NULL,
        [Obrigatorio] bit NOT NULL,
        [Checked] bit NOT NULL,
        [Ordem] int NOT NULL,
        [AtualizadoEm] datetime2 NOT NULL,
        [AtualizadoPor] nvarchar(max) NULL,
        CONSTRAINT [PK_MochilaItens] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Notas] (
        [Id] int NOT NULL IDENTITY,
        [Texto] nvarchar(max) NOT NULL,
        [CriadoPor] nvarchar(max) NULL,
        [CriadoEm] datetime2 NOT NULL,
        CONSTRAINT [PK_Notas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Plantoes] (
        [Id] int NOT NULL IDENTITY,
        [Data] date NOT NULL,
        [CuidadoraNome] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Plantoes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [Registros] (
        [Id] bigint NOT NULL IDENTITY,
        [Timestamp] datetime2 NOT NULL,
        [RegistradoPor] nvarchar(max) NULL,
        [Tipo] nvarchar(20) NOT NULL,
        [TaskId] nvarchar(max) NULL,
        [Spo2] int NULL,
        [Fc] int NULL,
        [Estado] nvarchar(max) NULL,
        [Esforco] tinyint NULL,
        [Temp] decimal(4,1) NULL,
        [Refeicao] nvarchar(max) NULL,
        [Aceitacao] nvarchar(max) NULL,
        [OQue] nvarchar(max) NULL,
        [Evento] nvarchar(max) NULL,
        [HoraDormiu] nvarchar(max) NULL,
        [HoraAcordou] nvarchar(max) NULL,
        [Monitor] bit NULL,
        [Subtipo] nvarchar(max) NULL,
        [Origem] nvarchar(max) NULL,
        [Peso] decimal(5,2) NULL,
        [Altura] decimal(5,1) NULL,
        [Obs] nvarchar(max) NULL,
        CONSTRAINT [PK_Registros] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [ConfigRefeicoes] (
        [Id] int NOT NULL IDENTITY,
        [ConfiguracaoId] int NOT NULL,
        [RefeicaoCodigo] nvarchar(max) NOT NULL,
        [Nome] nvarchar(max) NOT NULL,
        [Hora] time NOT NULL,
        [Obrigatoria] bit NOT NULL,
        [Ordem] int NOT NULL,
        CONSTRAINT [PK_ConfigRefeicoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConfigRefeicoes_Configuracoes_ConfiguracaoId] FOREIGN KEY ([ConfiguracaoId]) REFERENCES [Configuracoes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [ConfigTempHorarios] (
        [Id] int NOT NULL IDENTITY,
        [ConfiguracaoId] int NOT NULL,
        [Horario] time NOT NULL,
        CONSTRAINT [PK_ConfigTempHorarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConfigTempHorarios_Configuracoes_ConfiguracaoId] FOREIGN KEY ([ConfiguracaoId]) REFERENCES [Configuracoes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE TABLE [ConfigVitaisHorarios] (
        [Id] int NOT NULL IDENTITY,
        [ConfiguracaoId] int NOT NULL,
        [Horario] time NOT NULL,
        CONSTRAINT [PK_ConfigVitaisHorarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ConfigVitaisHorarios_Configuracoes_ConfiguracaoId] FOREIGN KEY ([ConfiguracaoId]) REFERENCES [Configuracoes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AtualizadoEm', N'EdredomIntervaloDias', N'FcBombinha', N'FcOxigenio', N'HoraDeitar', N'Notificacoes', N'Spo2Alvo') AND [object_id] = OBJECT_ID(N'[Configuracoes]'))
        SET IDENTITY_INSERT [Configuracoes] ON;
    EXEC(N'INSERT INTO [Configuracoes] ([Id], [AtualizadoEm], [EdredomIntervaloDias], [FcBombinha], [FcOxigenio], [HoraDeitar], [Notificacoes], [Spo2Alvo])
    VALUES (1, ''2026-01-01T00:00:00.0000000Z'', 15, 130, 140, ''19:00:00'', CAST(1 AS bit), 92)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AtualizadoEm', N'EdredomIntervaloDias', N'FcBombinha', N'FcOxigenio', N'HoraDeitar', N'Notificacoes', N'Spo2Alvo') AND [object_id] = OBJECT_ID(N'[Configuracoes]'))
        SET IDENTITY_INSERT [Configuracoes] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EdredomUltimaLavagem', N'RegistradoPor') AND [object_id] = OBJECT_ID(N'[Higienes]'))
        SET IDENTITY_INSERT [Higienes] ON;
    EXEC(N'INSERT INTO [Higienes] ([Id], [EdredomUltimaLavagem], [RegistradoPor])
    VALUES (1, NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'EdredomUltimaLavagem', N'RegistradoPor') AND [object_id] = OBJECT_ID(N'[Higienes]'))
        SET IDENTITY_INSERT [Higienes] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AtualizadoEm', N'AtualizadoPor', N'Checked', N'ItemCodigo', N'Nome', N'Obrigatorio', N'Ordem') AND [object_id] = OBJECT_ID(N'[MochilaItens]'))
        SET IDENTITY_INSERT [MochilaItens] ON;
    EXEC(N'INSERT INTO [MochilaItens] ([Id], [AtualizadoEm], [AtualizadoPor], [Checked], [ItemCodigo], [Nome], [Obrigatorio], [Ordem])
    VALUES (1, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''bico'', N''Bico'', CAST(1 AS bit), 1),
    (2, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''mam1'', N''Mamadeira com água (1)'', CAST(1 AS bit), 2),
    (3, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''mam2'', N''Mamadeira com água (2)'', CAST(0 AS bit), 3),
    (4, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''fruta'', N''🍌 Banana, 🍎 maçã ou um lanche'', CAST(1 AS bit), 4),
    (5, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''casaco'', N''Casaco bom'', CAST(1 AS bit), 5),
    (6, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''bombinhas'', N''Bombinhas + espaçador'', CAST(1 AS bit), 6),
    (7, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''capacarrinho'', N''Capa anti-ácaro do carrinho'', CAST(1 AS bit), 7),
    (8, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''oximetro'', N''Oxímetro portátil'', CAST(1 AS bit), 8),
    (9, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''cartao'', N''Cartão de emergência (diagnóstico + contatos + hospital)'', CAST(1 AS bit), 9),
    (10, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''medicacoes'', N''Medicações de uso contínuo'', CAST(0 AS bit), 10),
    (11, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''troca'', N''Troca de roupa'', CAST(0 AS bit), 11),
    (12, ''2026-01-01T00:00:00.0000000Z'', NULL, CAST(0 AS bit), N''lencos'', N''Lenços umedecidos'', CAST(0 AS bit), 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AtualizadoEm', N'AtualizadoPor', N'Checked', N'ItemCodigo', N'Nome', N'Obrigatorio', N'Ordem') AND [object_id] = OBJECT_ID(N'[MochilaItens]'))
        SET IDENTITY_INSERT [MochilaItens] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Hora', N'Nome', N'Obrigatoria', N'Ordem', N'RefeicaoCodigo') AND [object_id] = OBJECT_ID(N'[ConfigRefeicoes]'))
        SET IDENTITY_INSERT [ConfigRefeicoes] ON;
    EXEC(N'INSERT INTO [ConfigRefeicoes] ([Id], [ConfiguracaoId], [Hora], [Nome], [Obrigatoria], [Ordem], [RefeicaoCodigo])
    VALUES (1, 1, ''07:30:00'', N''Café da manhã'', CAST(1 AS bit), 1, N''cafe''),
    (2, 1, ''10:30:00'', N''Refeição das 10:30'', CAST(1 AS bit), 2, N''r1030''),
    (3, 1, ''16:00:00'', N''Refeição pós-soneca'', CAST(1 AS bit), 3, N''possoneca''),
    (4, 1, ''18:00:00'', N''Refeição das 18:00'', CAST(1 AS bit), 4, N''r1800''),
    (5, 1, ''18:40:00'', N''Mamadeira (suco ou leite reduzida)'', CAST(1 AS bit), 5, N''mamadeira'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Hora', N'Nome', N'Obrigatoria', N'Ordem', N'RefeicaoCodigo') AND [object_id] = OBJECT_ID(N'[ConfigRefeicoes]'))
        SET IDENTITY_INSERT [ConfigRefeicoes] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Horario') AND [object_id] = OBJECT_ID(N'[ConfigTempHorarios]'))
        SET IDENTITY_INSERT [ConfigTempHorarios] ON;
    EXEC(N'INSERT INTO [ConfigTempHorarios] ([Id], [ConfiguracaoId], [Horario])
    VALUES (1, 1, ''08:00:00''),
    (2, 1, ''15:00:00'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Horario') AND [object_id] = OBJECT_ID(N'[ConfigTempHorarios]'))
        SET IDENTITY_INSERT [ConfigTempHorarios] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Horario') AND [object_id] = OBJECT_ID(N'[ConfigVitaisHorarios]'))
        SET IDENTITY_INSERT [ConfigVitaisHorarios] ON;
    EXEC(N'INSERT INTO [ConfigVitaisHorarios] ([Id], [ConfiguracaoId], [Horario])
    VALUES (1, 1, ''07:00:00''),
    (2, 1, ''10:00:00''),
    (3, 1, ''13:00:00''),
    (4, 1, ''16:00:00''),
    (5, 1, ''19:00:00'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ConfiguracaoId', N'Horario') AND [object_id] = OBJECT_ID(N'[ConfigVitaisHorarios]'))
        SET IDENTITY_INSERT [ConfigVitaisHorarios] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ConfigRefeicoes_ConfiguracaoId] ON [ConfigRefeicoes] ([ConfiguracaoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ConfigTempHorarios_ConfiguracaoId] ON [ConfigTempHorarios] ([ConfiguracaoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ConfigVitaisHorarios_ConfiguracaoId] ON [ConfigVitaisHorarios] ([ConfiguracaoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cuidadoras_Nome] ON [Cuidadoras] ([Nome]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MochilaItens_ItemCodigo] ON [MochilaItens] ([ItemCodigo]) WHERE [ItemCodigo] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Plantoes_Data] ON [Plantoes] ([Data]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Registros_Timestamp] ON [Registros] ([Timestamp]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Registros_Tipo_Timestamp] ON [Registros] ([Tipo], [Timestamp]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260710193819_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260710193819_InitialCreate', N'8.0.10');
END;
GO

COMMIT;
GO

