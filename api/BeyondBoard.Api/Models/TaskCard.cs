namespace BeyondBoard.Api.Models;

//Ett uppgiftskort på tavlan. Ärver allt från Card.
//och lägger till der som bara uppgifter har.
public class TaskCard : Card
{
    //Status på uppgiften. Todo, InProgress eller Done.
    public TaskCardStatus Status { get; set; } = TaskCardStatus.Todo;

    //Vem är ansvarig för att utföra uppgiften?
    //Tomt = Öppet kort. "Ta kortet" och "Tilldela" sätter värdet.
    public int? AssignedToId { get; set; }
    public AppUser? AssignedTo { get; set; }
    
    //Bara datum, ingen tid.
    public DateOnly? Deadline { get; set; }

    //Priovarning, av eller på
    public bool IsPriority { get; set; }
    
    //Timmar i haltimmes-steg tex 0,5, 2, 4,5
    //Estimare = vad vi uppskattar att det tar i tid.
    //Actual = Vad det faktiskt tog i tid. Kan fyllas i när uppgiften är klar.
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }
    
    //Om uppgiften kommer från ett dokument.
    public int? SourceDocumentId { get; set; }
    public Document? SourceDocument { get; set; }
    
    //Kortets plats i kolumnen. Ett decimaltal gör att ett kort kan
    //läggas mellan två andra kort. tex, 1.5 mellan 1 & 2 utan att
    //alla kort behöver numreras om.
    public decimal SortOrder { get; set; }
}