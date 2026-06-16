ALTER PROCEDURE [dbo].[usp_GetHealthByParams]
@Title NVARCHAR(MAX)=NULL,
@ParentId int =null,
@OrganizationId int =null,
@PageSize INT = 10,
@PageIndex INT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @tblAllIds dbo.Ids_ListType,
        @tblFilteredIds dbo.Ids_ListType;

    IF @PageSize IS NULL OR @PageSize < 1 SET @PageSize = 10;
    IF @PageIndex IS NULL OR @PageIndex < 1 SET @PageIndex = 1;

    ;WITH cteFilters AS
    (
        SELECT h.Id
        FROM dbo.HealthParameters h
        WHERE h.DeletedOnDate  IS NULL 
          AND (@Title IS NULL OR h.Title LIKE '%' + @Title + '%')
          AND (@OrganizationId IS NULL OR h.OrganizationId = @OrganizationId  )
          AND (@ParentId IS NULL OR h.ParrentId = @ParentId )


    )

    INSERT INTO @tblAllIds (Id)
    SELECT DISTINCT Id
    FROM cteFilters;


    INSERT INTO @tblFilteredIds (Id)
    SELECT Id
    FROM @tblAllIds
    ORDER BY Id
    OFFSET ((@PageIndex - 1) * @PageSize) ROWS
    FETCH NEXT @PageSize ROWS ONLY;


    EXEC dbo.usp_GetHealthDetail @Ids = @tblFilteredIds;


    SELECT COUNT(1) AS TotalRecords
    FROM @tblAllIds;
END
GO
	