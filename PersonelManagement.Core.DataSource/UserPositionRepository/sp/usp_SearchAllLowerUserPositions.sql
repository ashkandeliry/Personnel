CREATE PROCEDURE usp_SearchAllLowerUserPositions
@userId BIGINT,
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

WITH cteUserPosition
AS
(
	SELECT p.Id,1 as positionLevel
	FROM Position p
	WHERE p.ParentId in (
	SELECT up.PositionId FROM UserPosition up WHERE up.UserId = @userId
	)
	UNION ALL
	SELECT p.Id,positionLevel+1 as level
	FROM Position p JOIN cteUserPosition c ON p.ParentId = c.id
),
cteFilters As(
	select up.Id from UserPosition up where up.PositionId in (
	select cte.Id from cteUserPosition cte
	)
)

INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.Id 
FROM cteFilters;

INSERT INTO @tblFilteredIds
SELECT DISTINCT TAI.id
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;

EXEC usp_GetUserPostionDetail @Ids = @tblFilteredIds

SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI

END
GO