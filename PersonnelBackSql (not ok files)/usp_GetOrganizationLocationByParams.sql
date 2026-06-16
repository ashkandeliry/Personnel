ALTER PROCEDURE [dbo].[usp_GetOrganizationLocationByParams]
    @IsItVisible BIT = NULL,
    @Title NVARCHAR(100) = NULL,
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

    SET @Title = NULLIF(LTRIM(RTRIM(@Title)), '');


    ;WITH cteFilters AS
    (
        SELECT o.Id
        FROM dbo.OrganizationLocations o
        WHERE o.IsDelete = 0
          AND (@IsItVisible IS NULL OR o.IsItVisible = @IsItVisible)
          AND (@Title IS NULL OR o.Title LIKE '%' + @Title + '%')
    )
    INSERT INTO @tblAllIds (Id)
    SELECT DISTINCT Id
    FROM cteFilters;


    ;WITH cteFilters AS
    (
        SELECT o.Id
        FROM dbo.OrganizationLocations o
        WHERE o.DeletedOnDate  IS NULL 
          AND (@IsItVisible IS NULL OR o.IsItVisible = @IsItVisible)
          AND (@Title IS NULL OR o.Title LIKE '%' + @Title + '%')
    )
    INSERT INTO @tblFilteredIds (Id)
    SELECT Id
    FROM cteFilters
    ORDER BY Id
    OFFSET ((@PageIndex - 1) * @PageSize) ROWS
    FETCH NEXT @PageSize ROWS ONLY;


    EXEC dbo.usp_GetOrganizationLocationDetail @Ids = @tblFilteredIds;


    SELECT COUNT(1) AS TotalRecords
    FROM @tblAllIds;
END
GO
