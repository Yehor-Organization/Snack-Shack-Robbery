// One of the game's models, cut out of its preview picture (public/art, see scripts/art.py). Decoration unless given alt.
export function Art({ name, alt = "", className, eager = false }: { name: string; alt?: string; className?: string; eager?: boolean }) {
  // eslint-disable-next-line @next/next/no-img-element
  return <img src={`/art/${name}.webp`} alt={alt} className={className} loading={eager ? "eager" : "lazy"} />;
}
