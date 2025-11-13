namespace GetWay.Share.Model.Personel.Core.Model.EducationVM;

public class EducationVM
{
    public int UserId { get; set; }
    public string DegreeLevel { get; set; }
    public string UniversityType { get; set; }
    public string ThesisTitle { get; set; }
    public DateTime FromYear { get; set; }
    public DateTime ToYear { get; set; }
    public string Province { get; set; }
    public string EducationalInstitution { get; set; }
    public string FieldOfStudy { get; set; }
    public string GPA { get; set; }
    public string Description { get; set; }
}

public class EducationListVM
{
    public long UserId { get; set; }
}
public class EducationDto
{
    public int Id { get; set; }
    public long UserId { get; set; }
    public string DegreeLevel { get; set; }
    public string UniversityType { get; set; }
    public string ThesisTitle { get; set; }
    public DateTime FromYear { get; set; }
    public DateTime ToYear { get; set; }
    public string Province { get; set; }
    public string EducationalInstitution { get; set; }
    public string FieldOfStudy { get; set; }
    public string GPA { get; set; }
    public string Description { get; set; }
}