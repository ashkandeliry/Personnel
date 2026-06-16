Alter PROCEDURE [dbo].[usp_GetSkillDetail]
@Ids dbo.Ids_ListType READONLY
AS
BEGIN
	SELECT 
		s.CreatedByUserId,
		s.CreatedOnDate,
		s.DeletedOnDate,
		s.DeletedByUserId,
		s.Id,
		s.IsDelete,
		s.LastModifiedByUserId,
		s.LastModifiedOnDate,
		s.ParentSkillId,
		s.SkillType,
		s.Title,
		s.FileId,
		s.TitleLogo
	FROM Skill s
	INNER JOIN @Ids i ON
	 s.Id = i.id
END

