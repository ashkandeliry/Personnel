
CREATE PROCEDURE usp_GetUpperUserIdsInChart
@userId BIGINT,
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
 As
 (
	 SELECT up.Id FROM dbo.UserPosition up 
	 WHERE 
	 up.PositionId in (
	  SELECT p.ParentId FROM dbo.Position p 
	  WHERE 1 = 1
	  AND (@isDeleted IS NULL OR p.IsDeleted = @isDeleted )
	  AND p.Id in 
	  (SELECT usp.PositionId FROM dbo.UserPosition usp WHERE usp.UserId = @userId))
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