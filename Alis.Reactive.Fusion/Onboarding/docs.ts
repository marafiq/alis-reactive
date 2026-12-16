const endings = ".!?";

export function xml(text: string): string {
  return text.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;");
}

export function summary(text: string | undefined, fallback: string): string {
  const plain = (text ?? "")
    .replace(/\{@link\s+([^}\s]+)[^}]*\}/g, "$1")
    .replace(/<[^>]+>/g, " ")
    .replaceAll("`", "")
    .replaceAll("*", "")
    .replace(/\s+/g, " ")
    .trim();
  const sentence = /^.*?[.!?](\s|$)/.exec(plain)?.[0].trim() ?? plain;
  if (sentence.length === 0) return xml(fallback);
  return xml(endings.includes(sentence.charAt(sentence.length - 1)) ? sentence : sentence + ".");
}
