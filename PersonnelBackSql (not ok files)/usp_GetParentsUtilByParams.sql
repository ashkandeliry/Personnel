CREATE PROC usp_GetParentsUtilByParams
@PositionId int,
@IsDeleted bit = NULL,
@Type int = NULL,
@pageSize INT =10,
@pageIndex INT =1
AS
BEGIN
DECLARE @tblAllIds AS Ids_ListType
   ,@tblFilteredIds AS Ids_ListType;
 
    IF (@pageSize IS NULL OR @pageSize < 1)
    SET @pageSize = 10;
	IF (@pageIndex IS NULL OR @pageIndex < 1)
    SET @pageIndex = 1;
 
WITH ctePosition AS (
	SELECT p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete
	FROM dbo.Position p WHERE p.Id = @PositionId
	UNION ALL
	SELECT p.Id,p.ParentId,p.OrganizationId,p.Type,p.Color,p.JobId,p.isCollapse,p.PositionType,p.Name,p.Level,p.IsDeleted,p.JobName,p.CreatedOnDate,p.CreatedByUserId,p.LastModifiedByUserId,p.LastModifiedOnDate,p.DeletedByUserId,p.DeletedOnDate,p.RecordStatus,p.IsDelete
	FROM dbo.Position p JOIN ctePosition c ON p.Id = c.ParentId
	),
cteFilters AS
(
	select cp.Id from ctePosition cp where 1=1 
	AND (@IsDeleted IS NULL OR IsDeleted = @IsDeleted)
	AND(@Type IS NULL OR type = @Type)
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