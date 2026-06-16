--1404/09/27 23:59:00

IF NOT EXISTS (SELECT * FROM sys.types st JOIN sys.schemas ss ON st.schema_id = ss.schema_id WHERE st.name = N'Ids_ListType' AND ss.name = N'dbo')
CREATE TYPE [dbo].[Ids_ListType] AS TABLE(
	[id] [bigint] NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO