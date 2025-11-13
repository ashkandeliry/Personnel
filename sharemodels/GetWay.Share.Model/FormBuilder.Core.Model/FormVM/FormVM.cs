using GetWay.Share.Model.Enums;

namespace FormGenerator.Core.Model
{
    public class CreateFormVM
    {
        public string FormName { get; set; }

        public string? FormDescription { get; set; }

        public DateTime FormDateBegin { get; set; }

        public DateTime FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }

        public List<CreateFormPageVM> PageVM { get; set; }

    }
    public class CreateFormPageVM
    {
        public string Name { get; set; } = null!;
        public string? TopDescription { get; set; }
        public string? BottomDescription { get; set; }
    }

    public class UpdateFormVM
    {
        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime FormDateBegin { get; set; }

        public DateTime FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }

        public List<EditPageVM> editPageVMs { get; set; }

    }
    public class GetFormVM
    {
        public int OrganizationId { get; set; }

    }
    public class GetDetaileByToken
    {
        public Guid FormId { get; set; }
        public string Token { get; set; }
    }
    public class FormDto
    {
        public Guid Id { get; set; }

        public int? LastModifiedByUserId { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }
        public DateTime CreatedOnDate { get; set; }

        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }
    }
    public class FormForQuestionDto
    {
        public Guid Id { get; set; }
        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }
    }
    public class FormForQuestionAnswerDto
    {
        public Guid Id { get; set; }
        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }

        public PageForQuestionAnswerDto pageForQuestionAnswerDto { get; set; }
    }

    public class FormByDateInput
    {
        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }
    }
    public class GetFormListByDateDto
    {
        public Guid Id { get; set; }

        public int? LastModifiedByUserId { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }
        public DateTime CreatedOnDate { get; set; }

        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }
    }

    public class FormAllDataDto
    {
        public FormAllDataDto()
        {
            FormPages = new List<FormPagesDto>();
            FormAnswerInstances = new List<FormAnswerInstanceDto>();
        }
        public Guid Id { get; set; }

        public int? LastModifiedByUserId { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? LastModifiedOnDate { get; set; }
        public DateTime CreatedOnDate { get; set; }

        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }

        public List<FormPagesDto> FormPages { get; set; }
        public List<FormAnswerInstanceDto> FormAnswerInstances { get; set; }
    }
    public class FormPagesDto
    {
        public FormPagesDto()
        {
            PageQuestions = new List<PageQuestionsDto>();
        }
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

        public List<PageQuestionsDto> PageQuestions { get; set; }
    }
    public class FormAnswerInstanceDto
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

    }

    public class PageQuestionsDto
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; } = null!;

        public string PreDefiendText { get; set; } = null!;

        public string? Description { get; set; }

        public bool? IsRepeatable { get; set; }

        public bool? IsMandatory { get; set; }

        public bool? IsParentChild { get; set; }

        public bool? HasComment { get; set; }

        public int? QuestionOrder { get; set; }

        public Guid? ElementId { get; set; }
    }

    /// <summary>
    /// Main Select for panel 
    /// </summary>
    public class FormTblDto_panel
    {
        public Guid Id { get; set; }

        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public List<PageTblDto_panel> Pages { get; set; }

    }

    public class PageTblDto_panel
    {
        public Guid Id { get; set; }

        public Guid FormId { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

        public List<QuestionTblDto_panel> Questions { get; set; }
    }

    public class QuestionTblDto_panel
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }
        public Guid? ConditionId { get; set; }
        public Guid? ChoiceSetId { get; set; }
        public int? LastModifiedByUserId { get; set; }
        public ChoiseSetTblDto_panel ChoiceSet { get; set; }

        public string Name { get; set; } = null!;

        public string PreDefiendText { get; set; } = null!;

        public string? Description { get; set; }

        public bool? IsRepeatable { get; set; }

        public bool? IsMandatory { get; set; }

        public bool IsParrent { get; set; }

        public bool? IsParentChild { get; set; }

        public bool? HasComment { get; set; }

        public int? QuestionOrder { get; set; }

        public Guid? ElementId { get; set; }

        public ElementTblDto_panel Element { get; set; }

    }

    public class ChoiseSetTblDto_panel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public int? Type { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public int? OrganizationId { get; set; }

        public List<ChoiseTblDto> ChoiseList { get; set; }
    }

    public class ChoiseTblDto
    {
        public Guid Id { get; set; }

        public Guid ChoiceSetId { get; set; }

        public Guid? ParentId { get; set; }

        public string? Name { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? Summery { get; set; }

        public string? Description { get; set; }

        public bool? IsDefaultAnswer { get; set; }
    }

    public class ElementTblDto_panel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public int? Type { get; set; }
        public int? LastModifiedByUserId { get; set; }

        public string? Query { get; set; }

        public string? QueryResult { get; set; }

        public bool? IsMultiSelect { get; set; }

        public bool? IsCombo { get; set; }

        public string? ClassName { get; set; }

        public string? Regex { get; set; }

        public int? Min { get; set; }

        public int? Max { get; set; }

        public string? Mask { get; set; }
    }

    public class AnswerInstanceTblDto
    {
        public Guid Id { get; set; }

        public Guid FormId { get; set; }

        public int CreatedByUserId { get; set; }
        public int? LastModifiedByUserId { get; set; }
        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

    }




    public class GetByToken_Panel
    {
        public Guid FormId { get; set; }
    }
    public class FormByToken_Panel
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }

        public int? OrgnizationId { get; set; }

        public List<AnswerInstanceByToken_Panel> AnswerInstance { get; set; }

    }
    public class QuestionAnswerByToken_Panel
    {
        public Guid Id { get; set; }

        public Guid AnswerInstanceId { get; set; }

        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;

        public DateTime CreatedOnDate { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public string? Comment { get; set; }

        public Guid? ChoiceId { get; set; }
        public ChoiceByToken_Panel Choice { get; set; }

        public QuestionByToken_panel Question { get; set; }
    }
    public class ChoiceByToken_Panel
    {
        public Guid Id { get; set; }

        public Guid ChoiceSetId { get; set; }

        public Guid? ParentId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? Name { get; set; }

        public string? Summery { get; set; }

        public string? Description { get; set; }

        public bool? IsDefaultAnswer { get; set; }
    }

    public class ChoiceSetByToken_panel
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; } = null!;

        public int? Type { get; set; }

        public List<ChoiceByToken_Panel> Choices { get; set; }
    }

    public partial class QuestionByToken_panel
    {
        public Guid Id { get; set; }

        public Guid? ParentId { get; set; }
        public Guid? ConditionId { get; set; }



        public Guid PageId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; } = null!;

        public string PreDefiendText { get; set; } = null!;

        public string? Description { get; set; }

        public bool? IsRepeatable { get; set; }

        public bool? IsMandatory { get; set; }

        public bool? IsParentChild { get; set; }

        public bool? HasComment { get; set; }

        public int? QuestionOrder { get; set; }

        public Guid? ElementId { get; set; }

        public ChoiceSetByToken_panel ChoiceSets { get; set; }
    }


    public class AnswerInstanceByToken_Panel
    {
        public Guid Id { get; set; }

        public Guid FormId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

        public List<QuestionAnswerByToken_Panel> QuestionAnswers { get; set; }
    }

}
