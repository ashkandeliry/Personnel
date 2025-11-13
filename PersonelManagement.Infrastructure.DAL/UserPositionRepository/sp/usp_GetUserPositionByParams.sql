
CREATE PROCEDURE usp_GetUserPositionByParams
@id BIGINT = NULL,
@type INT = NULL,
@userId BIGINT = NULL,
@orgId BIGINT = NULL,
@positionId BIGINT = NULL,
@isDeleted BIT = NULL,
@pageSize INT = 1,
@pageIndex INT = 1
AS
BEGIN
DECLARE @tblAllIds AS Ids_ListType
   ,@tblFilteredIds AS Ids_ListType;
 
IF @pageSize IS NULL
SET @pageSize = 1;
IF @pageIndex IS NULL
SET @pageIndex = 1;

WITH cteFilters 
AS
(
	SELECT up.Id FROM dbo.UserPosition up
	LEFT JOIN dbo.Position p
	ON up.PositionId = p.Id
	WHERE 
	up.Id = ISNULL(@id,up.Id)
	AND (@type IS NULL OR p.Type = @type)
	AND (@userId IS NULL OR up.UserId = @userId)
	AND (@orgId IS NULL OR p.OrganizationId = @orgId)
	AND (@positionId IS NULL OR up.PositionId = @positionId)
	AND (@isDeleted IS NULL OR up.IsDelete = @isDeleted)
)

INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.Id 
FROM cteFilters;

INSERT INTO @tblFilteredIds(id)
SELECT TAI.id 
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;

EXEC usp_GetUserPostionDetail @Ids = @tblFilteredIds

SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI

END
GO