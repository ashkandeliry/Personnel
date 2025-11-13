using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRBoxLibrary.Helper.Models;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateDocumentTypeVM
    {
        public string Name { get; set; }
    }
    
    public class UpdateDocumentTypeVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    
    public class DocumentTypeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    
    
    public class ListDocumentTypeVM
    {
        public int? pageSize { get; set; }
        public int? pageIndex { get; set; }
    }

}
