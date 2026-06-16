ALTER PROCEDURE [dbo].[usp_GetOrganizationLocationDetail]
    @Ids dbo.Ids_ListType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        o.Id,
        o.Address,
		o.CityId,
		o.Lang,
		o.Lat,
		o.Title,
		o.Province,
		o.OrganizationId,
		o.ManagerName,
        o.CreatedOnDate,
        o.CreatedByUserId,
        o.LastModifiedOnDate,
        o.LastModifiedByUserId,
        o.DeletedOnDate,
        o.DeletedByUserId,
        o.RecordStatus,
        o.IsDelete,
        o.IsItVisible
    FROM dbo.OrganizationLocations o
    INNER JOIN @Ids i 
        ON o.Id = i.Id;
END
GO
