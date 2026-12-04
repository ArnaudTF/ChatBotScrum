message = ""

while message != "/exit":
    message = str(
        input(
            "Bonjour, je suis l'assistant virtuel du campus horizon, comment puis-je vous aider ? \n"
        )
    )

    match message:
        case "/exit":
            print("Au revoir")
        case _:
            print("Je ne peux pas te répondre pour le moment \n")
