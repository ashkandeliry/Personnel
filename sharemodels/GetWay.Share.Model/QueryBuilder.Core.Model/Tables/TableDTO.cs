using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueryBuilder.Core.Model
{
    public class TableDTO
    {
        public string TableName { get; set; }
        public List<TableColumns> TableColumns { get; set; }
    }

    public class CreateTableByFile
    {
        public Guid FileId { get; set; }
        public string PageName { get; set; }
        public bool SetSystemDefaultKey { get; set; }
        public string TableName { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string ServerIp { get; set; }
        public string ProcessFileType { get; set; }
        public string DbName { get; set; }
        public int? Port { get; set; }
        public bool? Trusted_Connection { get; set; }
        public List<SelectedColumns> SelectedColumns { get; set; }
        public List<AllFileColumns> AllColumns { get; set; }
    }
    public class TableColumns
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int? MAXLength { get; set; }
        public string IsNullable { get; set; }
    }
    public class TableInfoInput
    {
        [Required(ErrorMessage ="وارد کردن نام جدول ضروری می باشد")]
        public string TableName1 { get; set; }
        [Required(ErrorMessage ="وارد کردن ستون جدول اجباری می باشد")]
        public string ColumneName1 { get; set; }
        [Required(ErrorMessage = "وارد کردن نام جدول ضروری می باشد")]
        public string TableName2 { get; set; }
        [Required(ErrorMessage = "وارد کردن ستون جدول اجباری می باشد")]
        public string ColumneName2 { get; set; }
    }
    public class ReadExcelFilesSheets
    {
        public Guid FileId { get; set; }
        public string SheetName { get; set; }
    }
    public class QueryRequest
    {
        public Guid? id { get; set; }
        public string MainTable { get; set; }
        public string CoulmnToJoin { get; set; }
        public List<TableToJoin> TableToJoins { get; set; }
        public List<WhereClouse> WhereClouse { get; set; }
        public List<ColumnsToSelect> ColumnsToSelect { get; set; }

    }
    public class TableToJoin
    {
        public Guid? id { get; set; }

        public string SourceTableName { get; set; }
        public string SourceFieldName { get; set; }

        public string TargetTableName { get; set; }
        public string TargetFieldName { get; set; }
        public string JoinType { get; set; }

    }
    public class WhereClouse
    {
        public Guid? id { get; set; }
        public string FirstSideTableName { get; set; }
        public string FirstSideFieldName { get; set; }
        public string SecondSideTableName { get; set; }
        public string SecondSideFieldName { get; set; }
        public string SecondSideFieldValue { get; set; }
        //public string? BetweenClouseValue { get; set; }
        public string Operand { get; set; }
        public string? Operator { get; set; }

    }
    public class ColumnsToSelect
    {
        public Guid? id { get; set; }
        public string TableName { get; set; }
        public string FieldName { get; set; }
        public string Alias { get; set; }

    }
    public class SelectedColumns
    {
        public string ColumnTitle { get; set; }
        public string ColumnDataType { get; set; }
    }
    
    public class AllFileColumns
    {
        public string ColumnTitle { get; set; }
        public string ColumnDataType { get; set; }
        public bool IsKeyField { get; set; } = false;
        public bool IsRequired { get; set; } = false;
    }
    
    public class ExcelSheet
    {
        public string Name { get; set; }
    }
    
    public class AccessTables
    {
        public string Name { get; set; }
    }
    
    public class SqlTablesDTO
    {
        public string Name { get; set; }
        public string DataBaseName { get; set; }
    }
    
    public class MySqlTablesDTO
    {
        public string Name { get; set; }
        public string DataBaseName { get; set; }
    }

    public class MySqlTableDataTypesDTO
    {
        public string COLUMN_NAME { get; set; }
        public string DATA_TYPE { get; set; }
        public string MaxLength { get; set; }
        public string IS_NULLABLE { get; set; }
        public string COLUMN_KEY { get; set; }
    }
    public class SqlTableDataTypesDTO
    {
        public string ColumnName { get; set; }
        public string DataType { get; set; }
        public string MaxLength { get; set; }
        public bool IsNullable { get; set; }
        public bool PrimaryKey { get; set; }
    }
    
    public class SqlTablesVM
    {
        public string ServerIP { get; set; }
        public string DataBaseName { get; set; }
        public bool Trusted_Connection { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
    }

    public class MySqlTableFieldsVM
    {
        public string? ServerIP { get; set; }
        public string? DataBaseName { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string TableName { get; set; }
    }
    public class MySqlTablesVM
    {
        public string? ServerIP { get; set; }
        public string? DataBaseName { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
    }
    
    public class SqlTableFieldsVM
    {
        public string ServerIP { get; set; }
        public string DataBaseName { get; set; }
        public bool Trusted_Connection { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string TableName { get; set; }
    }
    


}
