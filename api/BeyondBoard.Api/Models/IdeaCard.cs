namespace BeyondBoard.Api.Models;
// Ett kort i idébanken. Kan bli en uppgift, eller bara ligga där och vänta.
// Ärver allt från Card, men har inga egna fält än.
public class IdeaCard : Card
{
    public IdeaStatus IdeaStatus { get; set; } = IdeaStatus.New;
}