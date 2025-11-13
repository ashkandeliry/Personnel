using GetWay.Share.Model.Enums;

namespace QueryBuilder.Core.Model
{
    public class ImportDataMetaInfoSelectedColumns
    {
        public List<string> SelectedColumns { get; set; }
    }
    
    public class ImportDataMetaInfoAllColumns
    {
        public List<string> AllColumns { get; set; }
    }

    public class ImportDataMetaInfoListVM
    {
        public int? pageSize { get; set; }
        public int? pageIndex { get; set; }
    }
    public class ImportDataMetaInfoOutputDto
    {
        public Guid Id { get; set; }

        public string AllColumns { get; set; } = null!;
        public string SelectedColumns { get; set; } = null!;

        public string? PageName { get; set; }

        public Guid? FileId { get; set; }

        public ImportDataMetaInfoStatus Status { get; set; }

        public string? TableName { get; set; }

        public string? SourceDbUserId { get; set; }

        public string? SourceDbPassword { get; set; }

        public bool? SourceDbTrustedConnection { get; set; }

        public string? SourceDbServerIp { get; set; }

        public string? SourceDbName { get; set; }

        public int? SourceDbPort { get; set; }

        public string? SourceDbTableName { get; set; }

        public string? ProcessFileType { get; set; }
    }

}
