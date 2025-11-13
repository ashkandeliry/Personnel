

CREATE OR ALTER PROCEDURE usp_GetPersonnelInfo
    @Filters NVARCHAR(MAX),   
    @PageIndex INT = 1,
    @PageSize INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    IF @pageSize IS NULL OR @pageSize = 0
	SET @pageSize=1
	IF @pageIndex IS NULL OR @pageIndex = 0
	SET @pageIndex=1;

    DECLARE @FilterTable TABLE
    (
        UserId INT NULL,
        Year INT NULL,
        Month INT NULL,
        SectionId INT NULL,
        Section INT NULL   -- 1=Organization, 2=Job, 3=Position, 4=Department
    );

    INSERT INTO @FilterTable (UserId, Year, Month, SectionId, Section)
    SELECT 
        TRY_CAST(JSON_VALUE(value, '$.UserId') AS INT),
        TRY_CAST(JSON_VALUE(value, '$.Year') AS INT),
        TRY_CAST(JSON_VALUE(value, '$.Month') AS INT),
        TRY_CAST(JSON_VALUE(value, '$.SectionId') AS INT),
        TRY_CAST(JSON_VALUE(value, '$.Section') AS INT)
    FROM OPENJSON(@Filters);


    ;WITH FilteredUsers AS
    (
        SELECT DISTINCT u.UserId
        FROM dbo.Users u
        INNER JOIN @FilterTable f
            ON (
                (f.UserId IS NULL OR u.UserId = f.UserId)
                AND (f.Year IS NULL OR YEAR(u.CreatedOnDate) = f.Year)
                AND (f.Month IS NULL OR MONTH(u.CreatedOnDate) = f.Month)
            )
        WHERE
            (
                f.SectionId IS NULL OR f.Section IS NULL
                OR (
                    f.Section = 1 AND EXISTS (
                        SELECT 1 
                        FROM dbo.UserOrganization o 
                        WHERE o.UserId = u.UserId AND o.OrganizationId = f.SectionId
                    )
                )
                OR (
                    f.Section = 2 AND EXISTS (
                        SELECT 1 
                        FROM dbo.UserJobs j 
                        WHERE j.UserId = u.UserId AND j.JobId = f.SectionId
                    )
                )
                OR (
                    f.Section = 3 AND EXISTS (
                        SELECT 1 
                        FROM dbo.UserPosition p 
                        WHERE p.UserId = u.UserId AND p.PositionId = f.SectionId
                    )
                )
                --OR (
                --    f.Section = 4 AND EXISTS (
                --        SELECT 1 
                --        FROM dbo.UserDepartments d 
                --        WHERE d.UserId = u.UserId AND d.DepartmentId = f.SectionId
                --    )
                --)
            )
    )

    SELECT 
        u.UserId,
		u.FirstName,
		u.LastName,
        u.UserName,
        u.CreatedOnDate,
		(SELECT TOP 1 uj.JobId FROM UserJobs uj INNER JOIN @FilterTable ft 
		ON uj.JobId = ft.sectionId AND uj.UserId = ft.UserId) AS JobId,

		(SELECT TOP 1 uj.Title FROM UserJobs uj INNER JOIN @FilterTable ft 
		ON uj.JobId = ft.sectionId AND uj.UserId = ft.UserId) AS JobTitle,

		(SELECT TOP 1 uo.OrganizationId FROM UserOrganization uo INNER JOIN @FilterTable ft
		ON uo.OrganizationId = ft.sectionId AND uo.UserId = ft.UserId) AS OrganizationId,
		
		(SELECT TOP 1 o.Name FROM Organization o WHERE o.Id IN(
		SELECT uo.OrganizationId FROM UserOrganization uo INNER JOIN @FilterTable ft
		ON uo.OrganizationId = ft.sectionId AND uo.UserId = ft.UserId))
		AS OrganizationTitle,

		(SELECT TOP 1 up.PositionId FROM UserPosition up INNER JOIN @FilterTable ft 
		ON up.PositionId = ft.sectionId AND up.UserId = ft.UserId) AS PositionId,
		
		(SELECT TOP 1 p.Name FROM position p WHERE p.Id IN
		(SELECT up.Id FROM UserPosition up INNER JOIN @FilterTable ft
		ON up.PositionId = ft.sectionId AND up.UserId = ft.UserId))
		AS PositionTitle,

        COUNT(1) OVER() AS TotalCount
    FROM dbo.Users u
    INNER JOIN FilteredUsers fu ON fu.UserId = u.UserId
    ORDER BY u.UserId
    OFFSET (@PageIndex - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO
