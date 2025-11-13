alter PROC usp_GetSkillsByParams
@pageSize INT = 1,
@pageIndex INT = 1,
@parentId INT = NULL,
@Type TINYINT = NULL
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
SELECT s.id from dbo.Skill s 
where 
	(@Type IS NULL OR s.SkillType = @Type)
	AND
	(@parentId IS NULL OR s.ParentSkillId = @parentId)
	AND 
	s.DeletedOnDate is null
)
INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.Id 
FROM cteFilters;
 
INSERT INTO @tblFilteredIds(id)
SELECT TAI.id 
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;
 
EXEC usp_GetSkillDetail @ids = @tblFilteredIds
 
SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI
 
END
GO
 
 
