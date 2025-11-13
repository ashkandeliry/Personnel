SET QUOTED_IDENTIFIER ON
SET ANSI_NULLS ON
GO
CREATE PROCEDURE usp_GetPositionDetails
    @Ids dbo.Ids_ListType READONLY
AS
BEGIN
    SELECT DISTINCT(p.Id),p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete
    FROM dbo.Position p
    INNER JOIN @Ids i ON p.Id = i.Id
	LEFT JOIN dbo.UserPosition up ON up.PositionId = p.Id

END


