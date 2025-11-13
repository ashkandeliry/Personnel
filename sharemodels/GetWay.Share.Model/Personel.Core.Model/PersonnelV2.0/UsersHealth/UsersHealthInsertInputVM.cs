
using System.Collections.Generic;
using HRBoxLibrary.Helper.Models;

namespace PersonelManagement.Core.Model;

public class UsersHealthInsertInputVM
{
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

    public bool? BloodLipid { get; set; }
    public string? BloodLipidLevel { get; set; }

    public bool? BloodSugar { get; set; }

    public bool? BloodIron { get; set; }
    public string? BloodIronLevel { get; set; }

    public bool? VitaminD { get; set; }
    public string? VitaminDLevel { get; set; }
    public string? Description { get; set; }

    public Guid? FileId { get; set; }

    public DateTime? Date { get; set; }


}
