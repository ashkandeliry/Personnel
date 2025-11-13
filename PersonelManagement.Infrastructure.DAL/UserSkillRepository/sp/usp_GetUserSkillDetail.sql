create PROCEDURE [dbo].[usp_GetUserSkillDetail]
    @Ids dbo.Ids_ListType READONLY
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        us.Id,
        us.UserId,
        us.SkillId,
        sk.SkillType as [Type],
        sk.Title as [Title],
        us.Level,
        us.Grade,
        us.RecordStatus,
        us.IsDelete,
        us.CreatedByUserId,
        us.CreatedOnDate,
        us.LastModifiedByUserId,
        us.LastModifiedOnDate,
        us.DeletedByUserId,
        us.DeletedOnDate
    FROM dbo.UserSkill us
    inner join @Ids i ON us.Id = i.Id
    left join dbo.Skill sk ON sk.Id = us.SkillId
END
GO
