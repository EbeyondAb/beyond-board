// Alla anrop till backend går genom den här filen, så att adress,
// cookies och felhantering bara behöver ställas in på ett ställe.

const baseUrl = import.meta.env.VITE_API_URL;

// Kastas när API:et svarar med ett fel, t.ex. 401 om man inte är inloggad.
// Sidorna kan då kolla status och visa rätt meddelande.
export class ApiError extends Error {
    status: number;

    constructor(status: number, message: string) {
        super(message);
        this.status = status;
    }
}

export async function apiFetch<T>(path: string, options: RequestInit = {}): Promise<T> {
    const response = await fetch(`${baseUrl}${path}`, {
        ...options,
        // Skickar med inloggningscookien, annars vet API:et inte vem vi är
        credentials: "include",
        headers: {
            "Content-Type": "application/json",
            ...options.headers,
        },
    });

    if (!response.ok) {
        throw new ApiError(response.status, `Anropet till ${path} misslyckades (${response.status})`);
    }

    // 204 betyder att API:et inte skickar tillbaka något, t.ex. vid utloggning
    if (response.status === 204) {
        return undefined as T;
    }

    return response.json() as Promise<T>;
}