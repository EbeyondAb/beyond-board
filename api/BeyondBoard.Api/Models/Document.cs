using System.ComponentModel.DataAnnotations;

namespace BeyondBoard.Api.Models;

// Ett strategidokument i sidopanelen, t.ex. "Marknadsstrategi"
public class Document
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    // Styr var i sidopanelen dokumentet ligger (valfri)
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Senaste versionen som TipTap-JSON
    public string ContentJson { get; set; } = "{}";

    public int CreatedById { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public int? UpdatedById { get; set; }
    public AppUser? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Ordningen inom kategorin
    public int SortOrder { get; set; }

    // Tomt = aktivt dokument
    public DateTime? ArchivedAt { get; set; }
    
    
    //Alla sparade versioner & uppladdade bilder.
    public List<DocumentVersion> Versions { get; set; } = [];
    public List <DocumentImage> Images { get; set; } = [];
    
    // Skydd mot att två personer skriver över varandra.
    // SQL Server ändrar värdet automatiskt vid varje sparning.
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}