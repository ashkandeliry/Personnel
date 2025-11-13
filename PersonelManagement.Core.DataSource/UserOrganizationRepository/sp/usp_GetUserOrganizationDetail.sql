
CREATE PROCEDURE [dbo].[usp_GetUserOrganizationDetail]
@Ids dbo.Ids_ListType READONLY
AS
BEGIN
	SELECT 
		uo.Id,uo.UserId,uo.OrganizationId,uo.ExpirationDate,
		uo.ExtraGrade,uo.ExtraGradeExpiration,uo.MaximumFloatingGrade,
		uo.OrganizationScaleId,uo.JobSimilarityScore,uo.OrganizationSizeScore,
		uo.RemainingLeave,uo.InsuranceId,uo.IsAdmin,uo.DefaultOrganizationId,
		uo.PersonnelCode,uo.CreatedOnDate,uo.CreatedByUserId,
		uo.LastModifiedByUserId,uo.LastModifiedOnDate,uo.DeletedOnDate,uo.DeletedByUserId,
		uo.RecordStatus,uo.IsDelete,u.DisplayName
	FROM dbo.UserOrganization uo
	INNER JOIN @Ids i ON
	 uo.Id = i.id
	 INNER JOIN dbo.Users u ON
	 uo.UserId = u.UserId
END