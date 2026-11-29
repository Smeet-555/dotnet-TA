-- Lab 8: SQL script from InitialCreate to SeedData migration
-- Command: dotnet ef migrations script 20261123133348_InitialCreate 20261123133611_SeedData --output ./Scripts/InitialCreate_to_SeedData.sql
-- Inserts 3 Roles, 4 Users, 2 Courses using IDENTITY_INSERT

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] ON;
INSERT INTO [Roles] ([RoleId], [RoleName])
VALUES (1, N'Admin'),
(2, N'Faculty'),
(3, N'Student');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RoleId', N'RoleName') AND [object_id] = OBJECT_ID(N'[Roles]'))
    SET IDENTITY_INSERT [Roles] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'ProfilePicturePath', N'RoleId', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [CreatedAt], [Email], [FullName], [IsActive], [PasswordHash], [ProfilePicturePath], [RoleId], [UpdatedAt])
VALUES (1, '2026-01-01T00:00:00.0000000Z', N'admin@coursehub.local', N'Lab Admin', CAST(1 AS bit), N'LAB8_ADMIN_HASH_PLACEHOLDER', NULL, 1, NULL),
(2, '2026-01-01T00:00:00.0000000Z', N'faculty@coursehub.local', N'Lab Faculty', CAST(1 AS bit), N'LAB8_FACULTY_HASH_PLACEHOLDER', NULL, 2, NULL),
(3, '2026-01-01T00:00:00.0000000Z', N'student1@coursehub.local', N'Student One', CAST(1 AS bit), N'LAB8_STUDENT1_HASH_PLACEHOLDER', NULL, 3, NULL),
(4, '2026-01-01T00:00:00.0000000Z', N'student2@coursehub.local', N'Student Two', CAST(1 AS bit), N'LAB8_STUDENT2_HASH_PLACEHOLDER', NULL, 3, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'ProfilePicturePath', N'RoleId', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Users]'))
    SET IDENTITY_INSERT [Users] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CourseId', N'CourseCode', N'CourseTitle', N'CreatedAt', N'CreatedBy', N'Credits', N'FacultyId', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Courses]'))
    SET IDENTITY_INSERT [Courses] ON;
INSERT INTO [Courses] ([CourseId], [CourseCode], [CourseTitle], [CreatedAt], [CreatedBy], [Credits], [FacultyId], [UpdatedAt], [UpdatedBy])
VALUES (1, N'2401CS521', N'Building RESTful APIs with ASP.NET Core', '2026-01-01T00:00:00.0000000Z', 2, 3, 2, NULL, NULL),
(2, N'2401CS301', N'Data Structures', '2026-01-01T00:00:00.0000000Z', 2, 3, 2, NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CourseId', N'CourseCode', N'CourseTitle', N'CreatedAt', N'CreatedBy', N'Credits', N'FacultyId', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Courses]'))
    SET IDENTITY_INSERT [Courses] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261123133611_SeedData', N'9.0.0');

COMMIT;
GO
