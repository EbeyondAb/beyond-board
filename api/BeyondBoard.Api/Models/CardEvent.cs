namespace BeyondBoard.Api.Models;
//En rad per ändring på kortet. Raderna ändras aldrig i efterhand,
//så att historiken alltid visar exakt vad som hänt.

public class CardEvent
{
    public int Id { get; set; }
    
    public int CardId { get; set; }
    public Card Card { get; set; } = null!;
    
    //Vem som gjorde ändringen.
    public int UserId  { get; set; }
    public AppUser User { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; }
    
    // Vad om händer med kortet.
    //Created, Updated, Moved, Assigned eller Archived
    
    public CardEventType EventType { get; set; }
    
    //Vilket fält som ändrades. Tex, Deadline (tomt vid Created)
    public string? Field { get; set; }
    
    //Värdet före och efter tex; 18 mars ändras till 21 mars
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
}