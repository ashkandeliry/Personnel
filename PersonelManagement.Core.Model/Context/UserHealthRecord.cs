using System;
using System.Collections.Generic;

namespace PersonelManagement.Core.Model.Context;

public partial class UserHealthRecord
{
    public long Id { get; set; }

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

    public bool? DoesItrequireTreatment { get; set; }

    public virtual User User { get; set; } = null!;
}
