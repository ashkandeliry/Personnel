--1404/11/05 16:47:01

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[usp_GetAssetPermissionTypeDetails]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[usp_GetAssetPermissionTypeDetails] AS' 
END
GO
ALTER PROCEDURE [dbo].[usp_GetAssetPermissionTypeDetails]
(
    @Ids dbo.Ids_ListType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  
    apt.Id,
    apt.AssetType,
    apt.AssetId ,
    apt.HasAdd,
    apt.HasEdit,
    apt.HasDelete,
    apt.HasView,
    apt.CreatedByUserId,
    apt.CreatedOnDate,
    apt.LastModifiedByUserId,
    apt.LastModifiedOnDate,
    apt.DeletedByUserId,
    apt.DeletedOnDate,
    apt.RecordStatus,
    apt.IsDelete
    FROM dbo.AssetPermissionType apt
    INNER JOIN @Ids i ON apt.Id = i.Id
END
GO
