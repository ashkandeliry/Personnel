using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QueryBuilder.Core.Model
{
    public class ProcessDataVM
    {
        public Guid FileId { get; set; }
        public string SourceTableName { get; set; }
        public string DestinationTableName { get; set; }
        public string Cnn { get; set; }
        public ImportDataMetaInfoSelectedColumns Columns { get; set; }
    }
}