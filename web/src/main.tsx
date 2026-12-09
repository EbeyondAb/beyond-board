import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { createBrowserRouter } from "react-router";
import { RouterProvider } from "react-router/dom";
import "./index.css";
import App from "./App.tsx";
import BoardPage from "./pages/BoardPage.tsx";
import IdeasPage from "./pages/IdeasPage.tsx";
import DocumentsPage from "./pages/DocumentsPage.tsx";
import LoginPage from "./pages/LoginPage.tsx";
import NotFoundPage from "./pages/NotFoundPage.tsx";

// Här bestämmer vi vilken sida som visas för vilken adress.
// Adresserna är på svenska eftersom användarna ser dem.
const router = createBrowserRouter([
    // Inloggningen ligger utanför App, så att menyn inte syns innan man har loggat in
    { path: "/logga-in", element: <LoginPage /> },
    {
        path: "/",
        element: <App />,
        children: [
            { index: true, element: <BoardPage /> },
            { path: "ideer", element: <IdeasPage /> },
            { path: "dokument", element: <DocumentsPage /> },
            // Fångar alla adresser som inte finns
            { path: "*", element: <NotFoundPage /> },
        ],
    },
]);

createRoot(document.getElementById("root")!).render(
    <StrictMode>
        <RouterProvider router={router} />
    </StrictMode>,
);