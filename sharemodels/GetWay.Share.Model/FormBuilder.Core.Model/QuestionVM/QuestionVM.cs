namespace FormGenerator.Core.Model
{
    public class CreateQuestionVM
    {

        public Guid? ParentId { get; set; }

        public Guid PageId { get; set; }
        public Guid? ConditionId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        
        public string Name { get; set; }

        public string PreDefiendText { get; set; }

        public string Description { get; set; }

        public bool IsRepeatable { get; set; }

        public bool IsMandatory { get; set; }

        public bool IsParentChild { get; set; }

        public bool HasComment { get; set; }
        public bool IsParrent { get; set; }

        public int QuestionOrder { get; set; }

        public Guid ElementId { get; set; }
        public int OrgId { get; set; }

    }
    public class EditQuestionVM
    {
        public Guid? ParentId { get; set; }
        public Guid? ConditionId { get; set; }

        public Guid PageId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public string Name { get; set; }

        public string PreDefiendText { get; set; }

        public string Description { get; set; }

        public bool IsRepeatable { get; set; }

        public bool IsMandatory { get; set; }
        public bool IsParrent { get; set; }

        public bool IsParentChild { get; set; }

        public bool HasComment { get; set; }

        public int QuestionOrder { get; set; }

        public Guid ElementId { get; set; }

        public int OrgId { get; set; }

    }

    public class CheckConditionVM
    {
        public Guid QuestionId { get; set; }
        public string UserValue { get; set; }
    }
    public class GetQuestionDto
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public Guid PageId { get; set; }
        public Guid FormId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; }

        public string PreDefiendText { get; set; }

        public string Description { get; set; }

        public bool? IsRepeatable { get; set; }

        public bool? IsMandatory { get; set; }

        public bool? IsParentChild { get; set; }

        public bool? HasComment { get; set; }

        public int? QuestionOrder { get; set; }

        public Guid? ElementId { get; set; }

        public PageForQuestionDto pageForQuestionDto { get; set; }
        public FormForQuestionDto formForQuestionDto { get; set; }

    }



    public class GetQuestionWithChoicesDto
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public Guid ConditionId { get; set; }

        public Guid PageId { get; set; }
        public Guid FormId { get; set; }

        public Guid? ChoiceSetId { get; set; }
        public string Name { get; set; }

        public string PreDefiendText { get; set; }

        public string Description { get; set; }

        public bool IsRepeatable { get; set; }

        public bool IsMandatory { get; set; }

        public bool IsParentChild { get; set; }

        public bool HasComment { get; set; }

        public int QuestionOrder { get; set; }

        public Guid ElementId { get; set; }

        public GetQuestionChoiceSetDto getQuestionChoiceSetDto { get; set; }

    }

    public class GetQuestionChoiceSetDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public int? Type { get; set; }

        public List<GetQuestionChoiceDto> getQuestionChoiceDtos { get; set; }
    }

    public class GetQuestionChoiceDto
    {
        public Guid Id { get; set; }

        public Guid ChoiceSetId { get; set; }

        public Guid? ParentId { get; set; }

        public string? Name { get; set; }

        public string? Summery { get; set; }

        public string? Description { get; set; }

        public bool? IsDefaultAnswer { get; set; }

    }


    public class QuestionListInput
    {
        public int OrgId { get; set; }
    }




    public class GetQuestionByAnswersVM
    {
        public Guid FormId { get; set; }
    }

    public class GetQuestionByAnswersDto
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public Guid PageId { get; set; }
        public Guid FormId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public GetQuestionChoiceSetDto getQuestionChoiceSetDto { get; set; }

        public string Name { get; set; }

        public string PreDefiendText { get; set; }

        public string Description { get; set; }

        public bool IsRepeatable { get; set; }

        public bool IsMandatory { get; set; }

        public bool IsParentChild { get; set; }

        public bool HasComment { get; set; }

        public int QuestionOrder { get; set; }

        public Guid ElementId { get; set; }

        public QuestionAnswer_GetQuestionByAnswersDto Ansewer { get; set; }
    }

    public class QuestionAnswer_GetQuestionByAnswersDto
    {
        public Guid Id { get; set; }

        public Guid AnswerInstanceId { get; set; }

        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;
        public string? Comment { get; set; }

        public Guid? ChoiceId { get; set; }

        public GetQuestionChoiceDto QuestionChoiceDto { get; set; }
    }

}
