create PROC usp_GetUserSkillsByParams
    @pageSize INT = 1,
    @pageIndex INT = 1,
    @UserId BIGINT = NULL,
    @Type TINYINT = NULL
AS
BEGIN
    DECLARE @tblAllIds AS Ids_ListType,
            @tblFilteredIds AS Ids_ListType;

    IF @pageSize IS NULL SET @pageSize = 1;
    IF @pageIndex IS NULL SET @pageIndex = 1;

    WITH cteFilters AS
    (
        SELECT us.Id
        FROM dbo.UserSkill us
        INNER JOIN dbo.Skill sk ON us.SkillId = sk.Id
        WHERE
            (@UserId IS NULL OR us.UserId = @UserId)
            AND (@Type IS NULL OR sk.SkillType = @Type)
            AND us.DeletedOnDate IS NULL
            AND sk.DeletedOnDate IS NULL
    )
    INSERT INTO @tblAllIds(id)
    SELECT DISTINCT cteFilters.Id FROM cteFilters;

    INSERT INTO @tblFilteredIds(id)
    SELECT id
    FROM @tblAllIds
    ORDER BY id
    OFFSET ((@pageIndex - 1) * @pageSize) ROWS
    FETCH NEXT @pageSize ROWS ONLY;

    EXEC usp_GetUserSkillDetail @Ids = @tblFilteredIds;

    SELECT COUNT(1) AS TotalRecords FROM @tblAllIds;
END
GO
