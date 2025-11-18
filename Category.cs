using System.ComponentModel.DataAnnotations;

namespace _4LvlCatTSQLvsEF;

public class Category
{
    [Key]
    public long ID {get;set;}
    public required string Title {get;set;}
    public long? ParentID {get;set;}
    public Category ParentCategory { get; set; } 
}
