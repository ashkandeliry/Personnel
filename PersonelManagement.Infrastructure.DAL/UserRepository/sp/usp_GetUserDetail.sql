
ALTER PROCEDURE [dbo].[usp_GetUserDetail]
@Ids dbo.Ids_ListType READONLY
AS
BEGIN
	SELECT 
		u.UserId,
		u.Username,
		u.FirstName,
		u.LastName,
		u.IsSuperUser,
		u.DisplayName,
		u.NationalCode,
		u.Gender,
		u.BirthDate,
		u.PanelStatus,
		u.FatherName,
		u.UserType,
		u.IsForeign,
		u.Tell,
		u.Mobile,
		u.Email,
		u.MaritalStatusId,
		u.MilitaryStatusId,
		u.RequiredChangePassword,
		u.Password,
		u.PasswordResetToken,
		u.PasswordExpiration,
		u.CreatedOnDate,
		u.CreatedByUserId,
		u.LastModifiedByUserId,
		u.LastModifiedOnDate,
		u.DeletedByUserId,
		u.DeletedOnDate,
		u.DefaultOrganizationId,
		uo.PersonnelCode,
		p.JobName
	FROM dbo.Users u
		JOIN @Ids i ON u.UserId = i.id
		JOIN UserOrganization uo ON uo.UserId = u.UserId AND uo.DefaultOrganizationId = u.DefaultOrganizationId
		JOIN UserPosition up ON up.UserId = u.UserId
		JOIN Position p ON p.Id = up.PositionId
END

