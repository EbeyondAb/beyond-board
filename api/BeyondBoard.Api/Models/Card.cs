namespace BeyondBoard.Api.Models;

//Detta är basklass för atta kort. Uppgifter och Idéer ärver här i från och 
//sparas i samma tabelll. (TPH) EF Core lägger till en kolumn
//"CardType" som talar om  vilken sort varje rad är. 

public class Card
{
    public int Id { get; set; }
    
    //Enda obligatoriska fältet när man skapar ett kort.
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    //Högst en katergori, får dock saknas.
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    
    //Vem skapar kortet?
    public int CreatedById { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
   
    //När skapas kortet?
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    //Tomt = akrivt kort. Kort arkiveras i stället för att raderas. 
    public DateTime? ArchivedAt { get; set; }
    
}