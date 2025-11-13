namespace FormGenerator.Core.Model
{
    public class CreateChoiseSetVM
    {
        public string Name { get; set; }
        public int? OrganizationId { get; set; }
        public int? Type { get; set; }
        public List<CreateChoiseVM> Choises { get; set; }
    }
    public class CreateChoiseVM
    {
        public Guid? Parrentid { get; set; }
        public string Name { get; set; }
        public string Summery { get; set; }
        public string Description { get; set; }
        public bool IsDefaultAnswer { get; set; }
    }
    
    public class UpdateChoiseSetVM
    {
        public string Name { get; set; }
        public int? Type { get; set; }
        public int? OrganizationId { get; set; }
        public List<UpdateChoiseVM> Choises { get; set; }
    }
    public class UpdateChoiseVM
    {
        public Guid Id { get; set; }
        public Guid ChoiseSetId { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public string Summery { get; set; }
        public string Description { get; set; }
        public bool IsDefaultAnswer { get; set; }
    }

  
    public class ListChoiseSetVm
    {
        public int OrganizationId { get; set; }
    }
    public class ListChoiseSetDto
    {
        public string Name { get; set; }
        public int? Type { get; set; }
        public int? OrganizationId { get; set; }
    }
    public class GetChoiseSetDto
    {
        public string Name { get; set; }
        public int? Type { get; set; }
        public int? OrganizationId { get; set; }
        public List<GetChoiseDto> Choises { get; set; }
    }
    public class GetChoiseDto
    {
        public Guid Id { get; set; }
        public Guid ChoiseSetId { get; set; }
        public Guid? Parrentid { get; set; }
        public string Name { get; set; }
        public string Summery { get; set; }
        public string Description { get; set; }
        public bool? IsDefaultAnswer { get; set; }
    }
}
