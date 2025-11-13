using GetWay.Share.Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model
{
    public class TransactionDetailValueVm
    {
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public EntityRecordType entityRecordType { get; set; }
        public bool IsKeyField{ get; set; }
    }
    public class jsonDataNormalizeVm
    {
        public string PropertyName { get; set; }
        public dynamic PropertyValue { get; set; }
    }
    public class SagaTransactionsDetailValueVM
    {
        public Guid Id { get; set; }
        public string PropertyName { get; set; }
        public string ProperyValue { get; set; }
        public bool IsKeyField { get; set; }
        public EntityRecordType PropertyType { get; set; }

    }
    public class SagaTransactionsVM
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public string RecordId { get; set; }
        public RecordKeyType RecordKeyType { get; set; }
        public string TableName { get; set; }
        public bool RecordStatus { get; set; }
        public ActionType ActionType { get; set; }
    }
}
