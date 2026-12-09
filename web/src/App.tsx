import { NavLink, Outlet } from "react-router";

// Ramen runt alla sidor: menyn överst och sidan man står på under.
// Menyn är tillfällig för att testa routingen, den riktiga sidomenyn kommer i Fas 3.
export default function App() {
    return (
        <>
            <nav aria-label="Huvudmeny">
                <ul>
                    {/* end behövs, annars räknas "/" som aktiv på alla sidor */}
                    <li><NavLink to="/" end>Uppgiftstavla</NavLink></li>
                    <li><NavLink to="/ideer">Idébank</NavLink></li>
                    <li><NavLink to="/dokument">Dokument</NavLink></li>
                </ul>
            </nav>
            <main>
                {/* Här visas sidan som matchar adressen */}
                <Outlet />
            </main>
        </>
    );
}