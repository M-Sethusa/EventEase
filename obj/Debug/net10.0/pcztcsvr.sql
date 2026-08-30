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
CREATE TABLE [Events] (
    [EventID] int NOT NULL IDENTITY,
    [Description] nvarchar(max) NOT NULL,
    [EventName] nvarchar(max) NOT NULL,
    [EventStartDate] datetime2 NOT NULL,
    [EventEndDate] datetime2 NOT NULL,
    [ImageUrl] nvarchar(max) NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY ([EventID])
);

CREATE TABLE [Venues] (
    [VenueID] int NOT NULL IDENTITY,
    [VenueName] nvarchar(max) NOT NULL,
    [VenueLocation] nvarchar(max) NOT NULL,
    [Capacity] int NOT NULL,
    [ImageUrl] nvarchar(max) NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueID])
);

CREATE TABLE [Bookings] (
    [BookingID] int NOT NULL IDENTITY,
    [BookingDate] datetime2 NOT NULL,
    [VenueID] int NOT NULL,
    [EventID] int NOT NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([BookingID]),
    CONSTRAINT [FK_Bookings_Events_EventID] FOREIGN KEY ([EventID]) REFERENCES [Events] ([EventID]) ON DELETE CASCADE,
    CONSTRAINT [FK_Bookings_Venues_VenueID] FOREIGN KEY ([VenueID]) REFERENCES [Venues] ([VenueID]) ON DELETE CASCADE
);

CREATE INDEX [IX_Bookings_EventID] ON [Bookings] ([EventID]);

CREATE INDEX [IX_Bookings_VenueID] ON [Bookings] ([VenueID]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260414141114_InitialCreate', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Events_EventID];

ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Venues_VenueID];

ALTER TABLE [Bookings] ADD [Status] nvarchar(max) NULL;

ALTER TABLE [Bookings] ADD CONSTRAINT [FK_Bookings_Events_EventID] FOREIGN KEY ([EventID]) REFERENCES [Events] ([EventID]) ON DELETE NO ACTION;

ALTER TABLE [Bookings] ADD CONSTRAINT [FK_Bookings_Venues_VenueID] FOREIGN KEY ([VenueID]) REFERENCES [Venues] ([VenueID]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260414144445_AddStatusToBookings', N'10.0.5');

COMMIT;
GO

