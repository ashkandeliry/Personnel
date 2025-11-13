CREATE PROC usp_GetPositionByParams
@id bigint = NULL,
@parentId bigint = NULL,
@isDeleted bit = NULL,
@type int = NULL,
@orgId bigint = NULL,
@jobId bigint = NULL,
@userId bigint = NULL,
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
 
WITH cteFilters
AS
(
SELECT p.Id from dbo.Position p 
LEFT JOIN dbo.UserPosition up
ON up.PositionId = p.Id
where 
p.Id=ISNULL(@id,p.Id)
AND (@parentId IS NULL OR
(@ParentId = -1 AND p.ParentId IS NULL)
 OR 
(@ParentId <> -1 AND  p.ParentId = @parentId)
)
AND (@isDeleted IS NULL OR p.IsDeleted = @isDeleted)
AND (@type IS NULL OR p.Type = @type )
AND (@orgId IS NULL OR p.OrganizationId = @orgId)
AND (@jobId IS NULL OR p.JobId = @jobId)
AND (@userId IS NULL OR up.UserId = @userId)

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
 
 
