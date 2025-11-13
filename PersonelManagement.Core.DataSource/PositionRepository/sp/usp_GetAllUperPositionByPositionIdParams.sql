
CREATE PROC usp_GetAllUperPositionByPositionIdParams
@positionId bigint,
@isDeleted bit = NULL,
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
	FROM dbo.Position p WHERE p.Id = @positionId
    AND (@isDeleted IS NULL OR p.IsDeleted = @isDeleted)
	UNION ALL
	SELECT p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete	
	FROM dbo.Position p JOIN ctePosition c ON p.Id = c.ParentId 
	AND (@isDeleted IS NULL OR c.IsDeleted = @isDeleted)
	
	),
cteFilters AS (
	  select distinct cp.Id,cp.ParentId,cp.OrganizationId,cp.Type,cp.Color,cp.JobId,cp.isCollapse,cp.PositionType,cp.Name,cp.Level,cp.IsDeleted,cp.JobName,cp.CreatedOnDate,cp.CreatedByUserId,cp.LastModifiedByUserId,cp.LastModifiedOnDate,cp.DeletedByUserId,cp.DeletedOnDate,cp.RecordStatus,cp.IsDelete
	  from ctePosition cp where cp.Type = 1 AND  cp.Level <= 1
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