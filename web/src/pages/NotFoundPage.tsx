import { Link } from "react-router";

export default function NotFoundPage() {
    return (
        <>
            <h1>Sidan finns inte</h1>
            <p>
                Adressen du försökte nå finns inte.{" "}
                <Link to="/">Gå till uppgiftstavlan</Link>
            </p>
        </>
    );
}