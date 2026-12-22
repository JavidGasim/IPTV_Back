BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'UserAgent');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [UserAgent] nvarchar(500) NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'SearchQuery');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [SearchQuery] nvarchar(500) NULL;

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'Platform');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [Platform] nvarchar(30) NOT NULL;

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'IpAddress');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [IpAddress] nvarchar(45) NULL;

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'Country');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [Country] nvarchar(100) NULL;

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'City');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [City] nvarchar(100) NULL;

DECLARE @var6 nvarchar(max);
SELECT @var6 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ActivityLogs]') AND [c].[name] = N'Action');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ActivityLogs] DROP CONSTRAINT ' + @var6 + ';');
ALTER TABLE [ActivityLogs] ALTER COLUMN [Action] nvarchar(50) NOT NULL;

CREATE INDEX [IX_ActivityLogs_CreatedAtUtc] ON [ActivityLogs] ([CreatedAtUtc]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222182707_ConfigureActivityLog', N'10.0.15');

COMMIT;
GO

