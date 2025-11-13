using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueryBuilder.Core.Model
{
    public class QueryListVM
    {
        public int? pageIndex { get; set; }
        public int? pageSize { get; set; }
    }
    public class QueryVM
    {
        public string title { get; set; }
        public string query { get; set; }

        public QueryRequest request { get; set; }
    }
    
    public class QueryOutputDTO
    {
        public Guid? id { get; set; }
        public string title { get; set; }
        public string query { get; set; }
        public DateTime CreationDate { get; set; }
        public long CreatorUserId { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public long? LastModifierUserId { get; set; }
        public QueryRequest request { get; set; }
    }
}
