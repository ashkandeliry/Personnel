
using System.Collections.Generic;

namespace PersonelManagement.Core.Model;

public class UsersHealthOuputDTO
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string? Type { get; set; }

    public string? DrugAddiction { get; set; }

    public string? Smooking { get; set; }

    public string? BloodType { get; set; }

    public string? GastrointestinalDisease { get; set; }

    public string? AlcholConsumption { get; set; }

    public string? MusculoskeletalDisease { get; set; }

    public string? MentalHealthCondition { get; set; }

    public string? BloodSugarLevel { get; set; }

    public string? VitaminDlevel { get; set; }

    public string? BloodPressure { get; set; }

    public string? LiverEnzemStatus { get; set; }

    public string? Audiomentry { get; set; }

    public string? BreathTest { get; set; }

    public string? VisionTest { get; set; }

    public string? Ecg { get; set; }

    public string? BloodLipidLevel { get; set; }

    public string? BloodIronLevel { get; set; }

    public Guid? FileId { get; set; }

    public DateTime? Date { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedOnDate { get; set; }

    public long CreatedByUserId { get; set; }

    public long? LastModifiedByUserId { get; set; }

    public DateTime? LastModifiedOnDate { get; set; }

    public long? DeletedByUserId { get; set; }

    public DateTime? DeletedOnDate { get; set; }

    public bool IsDelete { get; set; }


    public User_On_UsersHealthGetInputVM User { get; set; } = null!;

}
public class User_On_UsersHealthGetInputVM
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
}