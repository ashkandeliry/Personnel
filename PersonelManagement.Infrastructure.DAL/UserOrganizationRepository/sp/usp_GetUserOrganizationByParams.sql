CREATE PROCEDURE [dbo].[usp_GetUserOrganizationByParams]
@id BIGINT = NULL,
@userId BIGINT = NULL,
@orgId BIGINT = NULL,
@displayName nvarchar(MAX) = NULL,
@personnelCode INT = NULL,
@isAdmin BIT = NULL,
@isSuperUser BIT = NULL,
@nationalCode nvarchar(10) = NULL,
@mobile nvarchar(15) = NULL,
@tell nvarchar(15) = NULL,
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
	SELECT uo.Id FROM dbo.UserOrganization uo
	LEFT JOIN dbo.Users u
	ON uo.UserId = u.UserId
	WHERE 
	uo.Id = ISNULL(@id,uo.Id)
	AND (@userId IS NULL OR uo.UserId = @userId)
	AND (@orgId IS NULL OR uo.OrganizationId = @orgId)
	AND (@isAdmin IS NULL OR uo.IsAdmin = @isAdmin)
	AND (@isSuperUser IS NULL OR u.IsSuperUser = @isSuperUser)
	AND (@personnelCode IS NULL OR uo.PersonnelCode = @personnelCode)
	AND (@displayName IS NULL OR u.DisplayName like N'%'+@displayName+'%')
	AND (@nationalCode IS NULL OR u.NationalCode like N'%'+@nationalCode+'%')
	AND (@mobile IS NULL OR u.Mobile like N'%'+@mobile+'%')
	AND (@tell IS NULL OR u.Tell like N'%'+@tell+'%')
)

INSERT INTO @tblAllIds(id)
SELECT DISTINCT cteFilters.Id 
FROM cteFilters;

INSERT INTO @tblFilteredIds(id)
SELECT TAI.id 
FROM @tblAllIds AS TAI
ORDER BY TAI.id
OFFSET ((@pageIndex - 1) * @pageSize) ROWS FETCH NEXT @pageSize ROWS ONLY;

EXEC [dbo].[usp_GetUserOrganizationDetail] @Ids = @tblFilteredIds

SELECT COUNT(1) TotalRecords
FROM @tblAllIds AS TAI

END
