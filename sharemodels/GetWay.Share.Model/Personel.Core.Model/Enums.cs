using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Core.Model
{
    public class Enums
    {
        public enum PersonelGroupType { ManagerUnit = -2 }
        public enum RegistrationType : byte
        {
            KarFarma = 1,
            KarJoo = 2
        }
        public enum SatisfactionsType : byte
        {
            lvl1,
            lvl2, 
            lvl3,
            lvl4
        }
        public enum UserRelationType : byte
        {
            Unknown,
            Father,
            Mother,
            child,
            Sister,
            Brother,
            Husband,
            Spouse,
        }
        public enum UserDocumentType : byte
        {
            Profile,
            Signature,
        }
    }
}
