import re
import unicodedata
from difflib import SequenceMatcher
from pathlib import Path

KB_PATH = "campus-horizon-knowledge-base.md"
SEUIL = 4.0
FALLBACK = (
    "Je suis un robot et je n'ai pas cette information. "
    "Contactez le secrétariat (rez-de-chaussée, poste interne 110)."
)


def norm(texte: str) -> str:
    """minuscules + sans accents, pour comparer proprement"""
    texte = unicodedata.normalize("NFD", texte.lower())
    return "".join(c for c in texte if unicodedata.category(c) != "Mn")


def load_kb(path: str = KB_PATH) -> list[dict]:
    try:
        text = Path(path).read_text(encoding="utf-8")
        entries = []
        for block in re.split(r"^## (?=KB-)", text, flags=re.M)[1:]:
            header, _, body = block.partition("\n")
            kb_id, _, title = header.partition(" — ")

            kw = re.search(r"\*\*Mots-clés :\*\*\s*(.+)", body)
            sections = {}
            for sec in body.split("### ")[1:]:
                name, _, content = sec.partition("\n")
                sections[name.strip()] = content.strip()

            questions = [
                q[2:].strip()
                for q in sections.get("Questions associées", "").splitlines()
                if q.startswith("- ")
            ]
            # la section "Informations de référence..." a parfois un suffixe
            answer = next(
                (
                    v
                    for k, v in sections.items()
                    if k.startswith("Informations de référence")
                ),
                "",
            )
            entries.append(
                {
                    "id": kb_id.strip(),
                    "title": title.strip(),
                    "keywords": [k.strip() for k in kw.group(1).split(",")]
                    if kw
                    else [],
                    "questions": questions,
                    "answer": answer,
                    "to_validate": "Statut spécifique" in body,
                }
            )
        return entries
    except FileNotFoundError as e:
        print(f"Le fichier markdown: {KB_PATH} n'existe pas!")
        raise e


def score(message: str, entry: dict) -> float:
    msg = norm(message)
    kw_hits = sum(
        1 for k in entry["keywords"] if re.search(rf"\b{re.escape(norm(k))}\b", msg)
    )
    best_q = max(
        (SequenceMatcher(None, msg, norm(q)).ratio() for q in entry["questions"]),
        default=0,
    )
    return kw_hits * 2 + best_q * 5


def answer(message: str, kb: list[dict]) -> str:
    best = max(kb, key=lambda e: score(message, e))
    if score(message, best) < SEUIL:
        return FALLBACK
    reply = best["answer"]
    if best["to_validate"]:
        reply += (
            "\n(Information non validée : confirmez auprès de l'accueil, poste 100.)"
        )
    return f"{reply}\n[Source : {best['id']} — {best['title']}]"


kb = load_kb()
message = ""

while message != "/exit":
    message = str(
        input(
            "Bonjour, je suis l'assistant virtuel du campus horizon, comment puis-je vous aider ? \n"
        )
    )
    if message == "/exit":
        print("Au revoir")
        break
    if message == "/aide":
        for e in kb:
            print(f"- {e['questions'][0]}" if e["questions"] else "")
        continue
    print(answer(message, kb), "\n")

