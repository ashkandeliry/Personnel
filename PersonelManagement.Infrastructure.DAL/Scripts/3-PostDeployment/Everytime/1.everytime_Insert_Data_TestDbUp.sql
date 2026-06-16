--1404/09/27 23:59:00

/*
IF NOT EXISTS(SELECT * 
	            FROM dbo.TestDbUp AS td
				WHERE td.code=2)
BEGIN
	INSERT INTO dbo.TestDbUp
		    ([code],[colNo2])
	VALUES ('2','testCol102')
END
GO
*/
