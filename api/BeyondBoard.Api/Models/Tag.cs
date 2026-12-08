namespace BeyondBoard.Api.Models;
//En fri tagg utan färg. Tex LinkedIn eller Lansering.
//Varje tagg finns bara en gång och kan sitta på många kort.
public class Tag
{
    public int Id { get; set; }
    
    //Unikt det ställer vi in i DbContext senare...
    public string Name { get; set; } = string.Empty;
}