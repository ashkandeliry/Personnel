ALTER PROCEDURE [dbo].[usp_GetHealthDetail]
    @Ids dbo.Ids_ListType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        h.Id,
        h.OrganizationId,
        h.Title,
		h.ParrentId as ParentId,
        h.CreatedOnDate,
        h.CreatedByUserId,
        h.LastModifiedOnDate,
        h.LastModifiedByUserId,
        h.DeletedOnDate,
        h.DeletedByUserId
    FROM dbo.HealthParameters h
    inner JOIN @Ids i 
        ON h.Id = i.Id

END
GO
