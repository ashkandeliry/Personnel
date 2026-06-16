--please do not remove it
CREATE PROCEDURE usp_GetFirstBossinChart22
    @PositionId BIGINT,
	@Type INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

	if @Type IS NULL 
	set @Type = 0

    DECLARE @UserId BIGINT;

    SELECT TOP 1 @UserId = up.UserId
    FROM dbo.Position p
    JOIN dbo.UserPosition up ON p.ParentId = up.PositionId
    WHERE p.Id = @PositionId
    ORDER BY up.Id DESC;

   
    IF @UserId IS NOT NULL
		BEGIN
			SELECT @UserId AS UserId;
		END
    ELSE
    BEGIN
		
		CREATE TABLE #Parents(Id BIGINT);
	 	
		INSERT INTO #Parents (Id)
		 
		exec usp_SearchPositionsParentsUtil @positionId = @PositionId,@type = @Type
		-----------
		WHILE EXISTS (SELECT 1 Id FROM #Parents)
			BEGIN
				DECLARE @Id BIGINT;

				SELECT TOP 1 @Id = Id FROM #Parents;

				select top 1 up.UserId from dbo.UserPosition up where up.PositionId = @Id order by up.Id desc

				DELETE FROM #Parents WHERE Id = @Id;
			END
		 -----------
    END
END


