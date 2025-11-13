CREATE PROC usp_GetAllLowerPositionsByPositionIdParams
@positionId bigint,
@isDeleted bit = NULL,
@type int = NULL,
@level int = NULL,
@pageSize INT =1,
@pageIndex INT =1
AS
BEGIN
DECLARE @tblAllIds AS Ids_ListType
   ,@tblFilteredIds AS Ids_ListType;
 
IF @pageSize IS NULL
SET @pageSize=1
IF @pageIndex IS NULL
SET @pageIndex=1;
 
WITH ctePosition AS (
			SELECT p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete
			FROM dbo.Position p	WHERE p.Id = @positionId
			AND (@isDeleted IS NULL OR p.IsDeleted = @isDeleted)
			UNION ALL
			SELECT p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete
			FROM dbo.Position p JOIN ctePosition c ON p.ParentId = c.id 
			AND (@isDeleted IS NULL OR p.IsDeleted = @isDeleted)
	),
cteFilters AS (
	  select cp.Id from ctePosition cp where 1=1 
	  AND (@type IS NULL OR cp.Type = @type)
	  AND (@level IS NULL OR cp.Level < @level)
)
INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.Id 
FROM cteFilters;
 
INSERT INTO @tblFilteredIds(id)
SELECT TAI.id 
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;
 
EXEC usp_GetPositionDetails @ids = @tblFilteredIds
 
SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI
 
END
GO