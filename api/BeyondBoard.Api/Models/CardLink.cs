namespace BeyondBoard.Api.Models;
// En pil från ett kort till ett annat, t.ex.
//   idé "Månatligt nyhetsbrev"  → BecameTask   → uppgift "Skriv första nyhetsbrevet"
//   uppgift "Utred: Påminnelse" → Investigates → idé "Påminnelse innan deadline"
public class CardLink
{
    public  int Id { get; set; }
    
    //Kortet pilen går från.
    public int FromCardId { get; set; }
    public Card FromCard { get; set; } = null!;
    
    //Kortet pilen går till
    public int ToCardId { get; set; }
    public Card ToCard { get; set; } = null!;
    
    public CardLinkType LinkType { get; set; }
    
    public int CreatedById { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    
}