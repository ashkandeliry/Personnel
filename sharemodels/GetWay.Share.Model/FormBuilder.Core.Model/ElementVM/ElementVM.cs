namespace FormGenerator.Core.Model
{
    public class CreateElementVM
    {
        public string Name { get; set; }
        public int Type { get; set; }
        public string Query { get; set; }
        public bool IsMultiSelect { get; set; }
        public string ClassName { get; set; }
        public string Regex { get; set; }
        public int? Min { get; set; }
        public int? Max { get; set; }
        public string Mask { get; set; }
        public int OrganizationId { get; set; }
    }
    
    public class UpdateElementVM
    {
        public string Name { get; set; }
        public int Type { get; set; }
        public string Query { get; set; }
        public bool IsMultiSelect { get; set; }
        public bool IsCombo { get; set; }
        public string ClassName { get; set; }
        public string Regex { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public string Mask { get; set; }
        public int OrganizationId { get; set; }
    }
    public class GetElementDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int Type { get; set; }

        public string Query { get; set; }

		public string? QueryResult { get; set; }

		public bool IsMultiSelect { get; set; }

        public bool IsCombo { get; set; }

        public string ClassName { get; set; }

        public string Regex { get; set; }

        public int Min { get; set; }

        public int Max { get; set; }

        public string Mask { get; set; }

        public int OrganizationId { get; set; }
    }
    
    public class ListElementDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int? Type { get; set; }
        public string ClassName { get; set; }
        public int? OrganizationId { get; set; }
    }

    public class ElementistVm
    {
        public int OrganizationId { get; set; }
    }

}
