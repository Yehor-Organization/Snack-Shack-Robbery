import Link from "next/link";

export default function NotFound() {
  return (
    <article className="prose" style={{ textAlign: "center" }}>
      <h1>Page not found</h1>
      <p className="updated">Somebody must have stolen it.</p>
      <Link href="/" className="btn btn-primary">
        Back to the hideout
      </Link>
    </article>
  );
}
