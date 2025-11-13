CREATE PROC usp_GetPositionsByWithoutParentParams
@orgId bigint,
@pageSize INT =1,
@pageIndex INT =1
AS
BEGIN
DECLARE 
   @tblAllIds AS Ids_ListType
   ,@tblFilteredIds AS Ids_ListType;
 
IF @pageSize IS NULL
SET @pageSize=1
IF @pageIndex IS NULL
SET @pageIndex=1;
 
WITH ctePosition AS (	
	select p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete 
	from dbo.Position p where p.OrganizationId = @orgId and p.IsDeleted != 1
		and p.ParentId not in 
	(select p.Id from 
	dbo.Position p where p.OrganizationId = @orgId and p.IsDeleted != 1)
	),
	
cteFilters AS (
	select cp.Id from ctePosition cp 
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