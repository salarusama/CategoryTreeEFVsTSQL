namespace _4LvlCatTSQLvsEF;

public class CategoryDto
{
    public long id { get; set; }
    public string title { get; set; }
    public long? parentID { get; set; }
    public string? parentTitle { get; set; }

}
