namespace BeyondBoard.Api.Models;
//Kopplingstabell för många till många:
//Ett kort kan ha många taggar och en tagg kan sitta på många kort.
//En rad = det här kortet har den här taggen.

public class CardTag
{
    public int CardId { get; set; }
    public Card Card { get; set; } = null!;
    
    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}