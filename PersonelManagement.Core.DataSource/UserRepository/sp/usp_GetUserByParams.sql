

CREATE PROC usp_GetUserByParams
@userId BIGINT = NULL,
@userName NVARCHAR(MAX) = NULL,
@password NVARCHAR(MAX) = NULL,
@displayName NVARCHAR(MAX) = NULL,
@email NVARCHAR(256) = NULL,
@mobile NVARCHAR(15) = NULL,
@nationalCode NVARCHAR(10) = NULL,
@orgId BIGINT = NULL,
@pageSize INT = 1,
@pageIndex INT = 1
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
SELECT u.UserId from dbo.Users u 
where 
(@userId IS NULL OR  u.UserId  = @userId)
AND (@userName IS NULL OR u.Username like N'%'+@userName+'%')
AND (@password IS NULL OR u.Password like N'%'+@password+'%' )
AND (@displayName IS NULL OR u.DisplayName like N'%'+@displayName+'%')
AND (@email IS NULL OR u.Email like N'%'+@email+'%' )
AND (@mobile IS NULL OR u.Mobile like N'%'+@mobile+'%')
AND (@nationalCode IS NULL OR u.NationalCode like N'%'+@nationalCode+'%')
AND (@orgId IS NULL OR u.DefaultOrganizationId = @orgId)
)
INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.UserId 
FROM cteFilters;
 
INSERT INTO @tblFilteredIds(id)
SELECT TAI.id 
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;
 
EXEC usp_GetUserDetail @ids = @tblFilteredIds
 
SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI
 
END
GO
 
 
