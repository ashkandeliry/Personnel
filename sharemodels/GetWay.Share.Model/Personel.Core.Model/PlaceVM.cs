using HRBoxLibrary.Helper.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreatePlaceVM:MultiLanguageVM
    {

        public int? ParentId { get; set; }

        public string? Name { get; set; }

        public string? Natinality { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public int? Plevel { get; set; }
    }
    
    public class UpdatePlaceVM
    {
        public int Id { get; set; }

        public int? ParentId { get; set; }

        public string? Name { get; set; }

        public string? Natinality { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public long CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public int? Plevel { get; set; }
    }
    
    public class PlaceDto
    {
        public int Id { get; set; }

        public int? ParentId { get; set; }

        public string? ML_Name { get; set; }

        public string? Natinality { get; set; }

        public string? ML_Description { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public DateTime LastModifiedOnDate { get; set; }

        public long CreatedByUserId { get; set; }

        public long LastModifiedByUserId { get; set; }

        public int? Plevel { get; set; }
    }
    public class PlaceListVM
    {
        public int? Page_Index { get; set; }
        
        public int? Page_Size { get; set; }

        public string? Name { get; set; }
    }

}
