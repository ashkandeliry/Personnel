using GetWay.Share.Model.Enums;

namespace FormGenerator.Core.Model
{
    public class CreateConditionVM
    {
        public string Name { get; set; }
        public List<CreateSubCondition> SubConditions { get; set; }
    }
    public class CreateSubCondition
    {
       // public Guid ConditionId { get; set; }

        public string Operand { get; set; } = null!;

        public string Value { get; set; } = null!;

        public Guid QuestionId { get; set; }
        public List<CreateSubConditionRelation> SubConditionRelations { get; set; } 
    }
    public class CreateSubConditionRelation
    {
       // public Guid SubConditionId { get; set; }

        public Operands OperandType { get; set; }
    }

    public class UpdateConditionVM
    {
        public string Name { get; set; }
        public List<UpdateSubCondition> SubConditions { get; set; }
    }
    public class UpdateSubCondition
    {
        // public Guid ConditionId { get; set; }
        public Guid Id { get; set; }
        public string Operand { get; set; } = null!;

        public string Value { get; set; } = null!;

        public Guid QuestionId { get; set; }
        public List<UpdateSubConditionRelation> SubConditionRelations { get; set; }
    }
    public class UpdateSubConditionRelation
    {
        // public Guid SubConditionId { get; set; }
        public Guid Id { get; set; }
        public byte OperandType { get; set; }
    }

    public class ConditionDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<SubConditionDTO> SubConditions { get; set; } = new List<SubConditionDTO>();
    }
    public class SubConditionDTO
    {
        public Guid Id { get; set; }

        public Guid ConditionId { get; set; }

        public string Operand { get; set; } = null!;

        public string Value { get; set; } = null!;

        public Guid QuestionId { get; set; }
        public List<SubConditionsRelationDTO> SubConditionsRelations { get; set; } = new List<SubConditionsRelationDTO>();
    }
    public  class SubConditionsRelationDTO
    {
        public Guid Id { get; set; }

        public Guid SubConditionId { get; set; }

        public byte OperandType { get; set; }

    }
    public class ConditionInput
    {

    }
}
