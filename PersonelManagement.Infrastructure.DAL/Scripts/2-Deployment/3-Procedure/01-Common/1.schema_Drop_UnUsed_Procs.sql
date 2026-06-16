--1404/09/27 23:59:00

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[usp_GetUserById]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[usp_GetUserById]
GO
