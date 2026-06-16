--1404/10/02 10:01:00


IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'org')
EXEC sys.sp_executesql N'CREATE SCHEMA [org]'
GO


IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = N'org1')
EXEC sys.sp_executesql N'CREATE SCHEMA [org1]'
GO

