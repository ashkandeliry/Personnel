--1404/11/05 16:49:01


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[usp_GetUserPermissionDetails]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[usp_GetUserPermissionDetails] AS' 
END
GO

ALTER PROCEDURE [dbo].[usp_GetUserPermissionDetails]
(
    @Ids dbo.Ids_ListType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  
    apt.Id,
    apt.UserOrganizationId,
    apt.OrganizationId ,
    apt.PositionId,
    apt.ExpireDate,
    apt.CreatedOnDate,
    apt.CreatedByUserId,
    apt.LastModifiedOnDate,
    apt.LastModifiedByUserId,
    apt.DeletedByUserId,
    apt.DeletedOnDate,
    apt.RecordStatus,
    apt.IsDelete
    FROM dbo.UserPermission apt
    INNER JOIN @Ids i ON apt.Id = i.Id
END
GO
