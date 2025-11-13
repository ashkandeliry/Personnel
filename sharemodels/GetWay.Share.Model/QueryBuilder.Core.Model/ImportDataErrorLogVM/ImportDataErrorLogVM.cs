namespace QueryBuilder.Core.Model
{

    public class ImportDataErrorLogListVM
    {
        public int? pageSize { get; set; }
        public int? pageIndex { get; set; }
    }
    public class ImportDataErrorLogOutputDto
    {
        public Guid Id { get; set; }

        public Guid ImportDataMetaInfoId { get; set; }

        public string ErrorMessage { get; set; } = null!;
    }

}
