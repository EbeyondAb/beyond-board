import { apiFetch } from "./client.ts";

// Samma fält som UserDto i backend (AuthController.cs).
// Ändras något där måste det ändras här också.
export type User = {
    id: number;
    name: string;
    email: string;
    avatarColor: string;
};

// Token hamnar i en cookie som webbläsaren sköter själv,
// så vi behöver inte spara något här, bara få tillbaka användaren
export function login(email: string, password: string) {
    return apiFetch<User>("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ email, password }),
    });
}

export function logout() {
    return apiFetch<void>("/api/auth/logout", { method: "POST" });
}

// Ger 401 om ingen är inloggad, används för att kolla det när appen startar
export function getCurrentUser() {
    return apiFetch<User>("/api/auth/me");
}