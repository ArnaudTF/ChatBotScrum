import re
import unicodedata
from difflib import SequenceMatcher
from pathlib import Path

# --- Configuration ---------------------------------------------------------
KB_PATH = "campus-horizon-knowledge-base.md"  # fichier source des Q/R
SEUIL = 4.0  # score minimum pour répondre (sinon redirection)
FALLBACK = (  # message envoyé quand le bot ne sait pas
    "Je suis un robot et je n'ai pas cette information. "
    "Contactez le secrétariat (rez-de-chaussée, poste interne 110)."
)


def norm(texte: str) -> str:
    # Met en minuscules et retire les accents pour comparer "Réfectoire" et "refectoire"
    """minuscules + sans accents, pour comparer proprement"""
    texte = unicodedata.normalize("NFD", texte.lower())
    return "".join(c for c in texte if unicodedata.category(c) != "Mn")


def load_kb(path: str = KB_PATH) -> list[dict]:
    # Lit le .md et le transforme en liste de fiches (une par bloc "## KB-xxx")
    # Chaque fiche contient : id, titre, mots-clés, questions, réponse, statut de validation
    text = Path(path).read_text(encoding="utf-8")
    entries = []
    # On découpe le fichier à chaque "## KB-" ; [1:] ignore l'en-tête avant la 1re fiche
    for block in re.split(r"^## (?=KB-)", text, flags=re.M)[1:]:
        # 1re ligne = "KB-XXX-000 — Titre", le reste = contenu de la fiche
        header, _, body = block.partition("\n")
        kb_id, _, title = header.partition(" — ")

        # Ligne "**Mots-clés :** a, b, c"
        kw = re.search(r"\*\*Mots-clés :\*\*\s*(.+)", body)
        # Range chaque sous-section "### Nom" dans un dictionnaire {nom: contenu}
        sections = {}
        for sec in body.split("### ")[1:]:
            name, _, content = sec.partition("\n")
            sections[name.strip()] = content.strip()

        # Questions associées : lignes commençant par "- "
        questions = [
            q[2:].strip()
            for q in sections.get("Questions associées", "").splitlines()
            if q.startswith("- ")
        ]
        # la section "Informations de référence..." a parfois un suffixe
        answer = next(
            (v for k, v in sections.items() if k.startswith("Informations de référence")),
            "",
        )
        entries.append({
            "id": kb_id.strip(),
            "title": title.strip(),
            "keywords": [k.strip() for k in kw.group(1).split(",")] if kw else [],
            "questions": questions,
            "answer": answer,
            "to_validate": "Statut spécifique" in body,  # fiche sécurité non validée
        })
    return entries


def score(message: str, entry: dict) -> float:
    # Note une fiche pour un message : 2 pts par mot-clé trouvé
    # + jusqu'à 5 pts selon la ressemblance avec la question associée la plus proche
    msg = norm(message)
    kw_hits = sum(
        1 for k in entry["keywords"]
        if re.search(rf"\b{re.escape(norm(k))}\b", msg)  # \b = mot entier
    )
    best_q = max(
        (SequenceMatcher(None, msg, norm(q)).ratio() for q in entry["questions"]),
        default=0,
    )
    return kw_hits * 2 + best_q * 5


def answer(message: str, kb: list[dict]) -> str:
    # Choisit la fiche avec le meilleur score ; sous le seuil -> redirection secrétariat
    # Sinon renvoie la réponse (+ avertissement si non validée) et la source
    best = max(kb, key=lambda e: score(message, e))
    if score(message, best) < SEUIL:
        return FALLBACK
    reply = best["answer"]
    if best["to_validate"]:
        reply += "\n(Information non validée : confirmez auprès de l'accueil, poste 100.)"
    return f"{reply}\n[Source : {best['id']} — {best['title']}]"


# --- Programme principal ---------------------------------------------------
# Charge la base une seule fois, puis boucle jusqu'à "/exit"
# "/aide" liste une question d'exemple par fiche
kb = load_kb()
message = ""

while message != "/exit":
    message = str(
        input(
            "Bonjour, je suis l'assistant virtuel du campus horizon, comment puis-je vous aider ? \n"
        )
    )
    if message == "/exit":
        break
    if message == "/aide":
        for e in kb:
            print(f"- {e['questions'][0]}" if e["questions"] else "")
        continue
    print(answer(message, kb), "\n")