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
