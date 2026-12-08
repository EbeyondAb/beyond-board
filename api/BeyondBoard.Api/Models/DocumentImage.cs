namespace BeyondBoard.Api.Models;

//En bild som laddas upp till ett dokument,
//Själva filen ligger i AzureBlob Storage, här sparas bara vart den finns.
public class DocumentImage
{
    public int Id { get; set; }
    
    public int DocumentId { get; set; }
    public Document Document { get; set; } = null!;
    
    //Filens namna i BlobStorage
    public string BlobName { get; set; } = string.Empty;
    
    //Alt text som krävs om man inte kryssar dekorativa bilder. 
    public string AltText { get; set; } = string.Empty;
    
    //Kryssrutan för om bilden bara ska vara dekorativ (utan alt text)
    public bool IsDecorative { get; set; }
    
    public int UploadedById { get; set; }
    public AppUser UploadedBy { get; set; } = null!;
    public DateTime UploadedAt { get; set; }
    }