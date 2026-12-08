namespace BeyondBoard.Api.Models;

//Status flr uppgifter på tavlan
public enum TaskCardStatus
{
    Todo, // Att göra
    InProgress, // Pågår
    Done //Klart
}

//Status för idéer i idébanken.
public enum IdeaStatus
{
    New, // Ny
    BecameTask, // Blev uppgift
    Parked  // Parkerad
}

//Typ av koppling mellan två kort.
public enum CardLinkType
{
    BecameTask, // ide till uppgift
    Investigated, //utredningsuppgift till ide
    Related  // allmän koppling
}

//Typ av händelse i kortets historik.

public enum CardEventType
{
    Created,
    Updated,
    Moved,
    Assigned,
    Archived
}
