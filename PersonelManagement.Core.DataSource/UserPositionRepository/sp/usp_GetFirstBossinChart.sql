ALTER PROCEDURE [dbo].[usp_GetFirstBossinChart]
    @PositionId BIGINT,
    @Type INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    --IF @Type IS NULL 
    --    SET @Type = 0;

    DECLARE @UserId BIGINT;

    SELECT TOP 1 @UserId = up.UserId
    FROM dbo.Position p
    JOIN dbo.UserPosition up ON p.ParentId = up.PositionId
    WHERE p.Id = @PositionId
    ORDER BY up.Id DESC;

    IF @UserId IS NOT NULL
    BEGIN
        SELECT @UserId AS UserId;
        RETURN;
    END;

    CREATE TABLE #Parents ([Id] BIGINT);

    INSERT INTO #Parents ([Id])
    EXEC usp_SearchPositionsParentsUtilOnlyId 
        @positionId = @PositionId,
        @type = @Type

    WHILE EXISTS (SELECT 1 FROM #Parents)
    BEGIN
        DECLARE @Id BIGINT;

        SELECT TOP 1 @Id = Id FROM #Parents;

        SELECT TOP 1 @UserId = up.UserId
        FROM dbo.UserPosition up 
        WHERE up.PositionId = @Id 
        ORDER BY up.Id DESC;

		IF @UserId IS NOT NULL
        BEGIN;
            BREAK;
        END

        DELETE FROM #Parents WHERE Id = @Id;
    END;

    DROP TABLE #Parents;

    SELECT @UserId AS UserId;
END
