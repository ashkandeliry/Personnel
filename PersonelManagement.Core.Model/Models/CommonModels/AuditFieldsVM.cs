namespace PersonelManagement.Core.Model.Models.CommonModels
{
    public class AuditFieldsVM
    {
        public long CreatedByUserId { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public long? DeletedByUserId { get; set; }
        public DateTime? DeletedOnDate { get; set; }
        public long? LastModifiedByUserId { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }

    }
}
