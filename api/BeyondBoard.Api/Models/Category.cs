namespace BeyondBoard.Api.Models;

// Marknad, App-backend, App-frontend, Bugg, Administrativt …
// Delas av kort och dokument.
public class Category
{
    public int Id { get; set; }

    // T.ex. "Marknad"
    public string Name { get; set; } = string.Empty;

    // Färgnyckel ur paletten, t.ex. "gold", "mint", "purple".
    // Frontend väljer ljus/bas/mörk nyans utifrån nyckeln.
    public string Color { get; set; } = string.Empty;

    // Ordningen i sidopanelen
    public int SortOrder { get; set; }
}