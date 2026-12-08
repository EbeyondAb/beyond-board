namespace BeyondBoard.Api.Models;

//En sparad ögonblickbild av ett doc.
//Varje gång man klickar på spara, skapas en ny version.

public class DocumentVersion
{
    public int Id { get; set; }
    
    public int DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    
    //1,2,3 osv per dokument
    public int VersionNumber { get; set; }
    
    //Title sparas också, så att inte en gammal verson visar dagens titel.
    public string Title { get; set; } = string.Empty;
    
    //Innehållet som Tip-Tap-JSON vif just den sparningen.
    public string ContentJson { get; set; } = "{}";
    
    public int CreatedById { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}