using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;

namespace Salary.Core.Model
{
    public class CreateAttendanceParameterVM
    {
        public string Name { get; set; } = null!;
        public int Code { get; set; }
    }
    public class UpdateAttendanceParameterVM
    {
        public int Code { get; set; }
        public string Name { get; set; } = null!;
    }
    public class AttendanceParameterDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; } = null!;
    }

    public class AttendanceParameterWithDependenciesDto
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public List<SalaryCalculationCoefficientDto> CalculationCoefficient { get; set; }
    }

    public class GetAttendanceParameterDTO
    {
        public List<AttendanceParameterWithDependenciesDto> MamurieatAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> EzafekarAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> KasrkarAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> GhebatAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> TajilAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> TakhirAtt { get; set; }
        public List<AttendanceParameterWithDependenciesDto> ShabKariAtt { get; set; }
    }
    public class GetAttendanceParameterVM
    {
    }


}
public static class AttendanceParameterFilteringKeys
{
    public static string Mamurieat { get; set; } = "Mamurieat";
    public static string Ezafekar { get; set; } = "Ezafekar";
    public static string Kasrkar { get; set; } = "Kasrkar";
    public static string Ghebat { get; set; } = "Ghebat";
    public static string Tajil { get; set; } = "Tajil";
    public static string Takhir { get; set; } = "Takhir";
    public static string ShabKari { get; set; } = "ShabKari";
}
