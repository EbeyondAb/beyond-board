namespace BeyondBoard.Api.Models;
//En kommentar på ett kort

public class Comment
{
    public int Id { get; set; }
    
    // Vilket kort
    public int CardId { get; set; }
    public Card Card { get; set; } = null!;
    
    //Vem kommenterar
    public int AuthorId { get; set; }
    public AppUser Author { get; set; } = null!;
    
    //Själva texten i kommentaren. Vanlig text.
    public string Body { get; set; } = string.Empty;
   
    //När kommentaren skrevs.
    public DateTime CreatedAt { get; set; }
}