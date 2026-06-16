
ALTER PROCEDURE [dbo].[usp_GetAssetPermissionDetails]
    @Ids dbo.Ids_ListType READONLY
AS
BEGIN
    SELECT DISTINCT(ap.Id),ap.AssetType,ap.AssetId,ap.UserPermissionId,ap.HasInherit,ap.HasAdd,ap.HasEdit,ap.HasDelete,ap.HasView,ap.CreatedOnDate,ap.CreatedByUserId,ap.LastModifiedByUserId,ap.LastModifiedOnDate,ap.DeletedByUserId,ap.DeletedOnDate,ap.RecordStatus,ap.IsDelete
    FROM dbo.AssetPermission ap
    INNER JOIN @Ids i ON ap.Id = i.Id
END