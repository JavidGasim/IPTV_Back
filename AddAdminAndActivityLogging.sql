BEGIN TRANSACTION;
CREATE TABLE [ActivityLogs] (
    [Id] bigint NOT NULL IDENTITY,
    [CreatedAtUtc] datetime2 NOT NULL,
    [IpAddress] nvarchar(max) NULL,
    [Country] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [Platform] nvarchar(max) NOT NULL,
    [UserAgent] nvarchar(max) NULL,
    [Action] nvarchar(max) NOT NULL,
    [SearchQuery] nvarchar(max) NULL,
    CONSTRAINT [PK_ActivityLogs] PRIMARY KEY ([Id])
);

CREATE TABLE [AdminRegistrationRequests] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(450) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [ApprovalCodeHash] nvarchar(max) NOT NULL,
    [ApprovalCodeExpiresAtUtc] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    [ReviewedAtUtc] datetime2 NULL,
    [ReviewedBy] nvarchar(max) NULL,
    CONSTRAINT [PK_AdminRegistrationRequests] PRIMARY KEY ([Id])
);

CREATE TABLE [AdminUsers] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(450) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [IsOwner] bit NOT NULL,
    [CreatedAtUtc] datetime2 NOT NULL,
    CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_AdminRegistrationRequests_Email] ON [AdminRegistrationRequests] ([Email]) WHERE [Status] = 'Pending';

CREATE UNIQUE INDEX [IX_AdminUsers_Email] ON [AdminUsers] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261222144943_AddAdminAndActivityLogging', N'10.0.15');

COMMIT;
GO

