using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

Console.WriteLine("Initialisation du chatbot en cours...");

// 2. Préparation de la FAQ et calcul des vecteurs UNE SEULE FOIS au démarrage
var faq = new Dictionary<string, string>
{
    	
["Quelle est l'adresse du Campus Horizon ?"] = "Le Campus Horizon est situé rue des Tilleuls 12.",	
["Je dois me rendre dans la salle S1.06. Quel chemin dois-je prendre depuis l'entrée principale ?"] = "Empruntez l'escalier principal situé en face de l'entrée. Montez au premier étage et dirigez-vous vers la gauche, où se trouvent les salles S1.05 à S1.08.",
["Puis-je me rendre à l'accueil le mercredi à 15 h ?"] = "Non, le mercredi, l'accueil ferme à 12 h 30.",	
["Quels sont les horaires d'ouverture du secrétariat ?"] = "Le secrétariat est ouvert du lundi au vendredi de 9 h à 12 h et de 13 h à 16 h, sauf le mercredi après-midi, où il est fermé.",	
["Je viens en voiture pour ma formation. Où puis-je me garer et ai-je besoin d'un badge ?"] = "Vous pouvez vous garer sur le parking visiteurs et stagiaires situé derrière le bâtiment, accessible par la rue des Tilleuls. Il dispose de 40 places et aucun badge n'est nécessaire.",	
["Je suis en fauteuil roulant. Comment puis-je accéder à une salle informatique au deuxième étage depuis le parking ?"] = "Deux places réservées aux personnes à mobilité réduite se trouvent devant l'entrée latérale. Cette entrée est de plain-pied et équipée d'une rampe. Rejoignez l'accueil, puis prenez l'ascenseur situé à sa gauche jusqu'au deuxième étage, où se trouvent les salles informatiques S2.01 à S2.04.",	
["Est-il possible d'acheter un repas directement au réfectoire ou dois-je apporter mon déjeuner ?"] = "Aucun repas n'est préparé au réfectoire. Vous devez apporter votre déjeuner. Deux micro-ondes sont à votre disposition. Le réfectoire est ouvert de 11 h 45 à 13 h 45.",	
["J'ai oublié mon repas. Où puis-je acheter un sandwich à proximité et jusqu'à quelle heure ?"] = "Vous pouvez vous rendre à la boulangerie Le Fournil, située rue des Tilleuls 40, à cinq minutes à pied du campus. Elle propose des sandwichs jusqu'à 14 h.",	
["Que dois-je faire si une alarme retentit pendant ma formation et où dois-je me rassembler ?"] = "Quittez le bâtiment par la sortie la plus proche sans utiliser l'ascenseur. Rejoignez le point de rassemblement situé sur le parking visiteurs, côté rue des Tilleuls, près du panneau vert. Votre formateur y effectuera l'appel.",	
["En cas d'évacuation, que dois-je faire si je ne peux pas emprunter les escaliers ?"] = "Selon la procédure du Campus Horizon, vous devez attendre dans la cage d'escalier avec une personne accompagnante et prévenir l'accueil au poste 100. N'utilisez pas l'ascenseur. Le numéro d'urgence est le 112.",	
["Puis-je venir au Campus Horizon avec un chien guide et où se trouvent les toilettes adaptées ?"] = "Oui, les chiens guides sont acceptés dans tout le bâtiment. Des toilettes adaptées sont disponibles au rez-de-chaussée et au premier étage.",	
["Je suis malade et je ne pourrai pas assister à ma formation. Qui dois-je prévenir et dans quel délai dois-je remettre mon certificat ?"] = "Vous devez signaler votre absence à l'accueil, joignable au poste 100 ou à l'adresse accueil@campus-horizon.example. Votre certificat doit être remis dans les 48 heures.",	
["Est-il autorisé de fumer au Campus Horizon ?"] = "Il est interdit de fumer à l'intérieur du bâtiment. Une zone fumeurs est prévue dans la cour, derrière le réfectoire.",	
["Comment puis-je me connecter au réseau Wi-Fi en tant que stagiaire ?"] = "Sélectionnez le réseau Wi-Fi Horizon-Stagiaires. Le mot de passe vous est communiqué par votre formateur le premier jour de formation.",
["Où puis-je imprimer mes documents et combien de pages puis-je imprimer gratuitement chaque jour ?"] = "Une imprimante est disponible au rez-de-chaussée, près de l'accueil. Vous pouvez imprimer gratuitement 20 pages par jour.",	
["Mon ordinateur ne fonctionne plus dans la salle informatique. Qui dois-je contacter ?"] = "Vous devez contacter le support technique au poste 140.",	
["J'arrive en train. Comment puis-je rejoindre le Campus Horizon depuis la gare ?"] = "Le Campus Horizon se trouve à quinze minutes à pied de la gare. Vous pouvez également emprunter le bus 12 jusqu'à l'arrêt « Les Tilleuls », situé à trois arrêts de la gare et à deux minutes à pied de l'entrée principale.",	
["Je souhaite contacter la responsable qualité et la coordinatrice pédagogique. Quels sont leurs noms et leurs numéros de poste respectifs ?"] = "La responsable qualité est Mme Perrin, joignable au poste 130. La coordination pédagogique est assurée par Mme Laurent, joignable au poste 120.",	
["Quel est le mot de passe exact du réseau Wi-Fi Horizon-Stagiaires ?"] = "Le mot de passe exact ne figure pas dans les documents à ma disposition. Il est communiqué par votre formateur le premier jour de formation. Je vous invite à vous adresser à celui-ci.",	
["Combien coûte l'impression d'une page supplémentaire lorsque j'ai dépassé mon quota journalier gratuit ?"] = "Les documents indiquent que 20 pages par jour sont gratuites, mais ne précisent pas les conditions ni le tarif au-delà de ce quota. Je vous invite à contacter l'accueil au poste 100 pour obtenir cette information."
	
};

Console.WriteLine("\nBonjour ! Posez-moi votre question (ex. : accès, horaires, Wi-Fi) ou tapez /exit pour quitter :");

while (true)
{
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) continue;

    // Quitte immédiatement le programme si l'utilisateur tape /exit
    if (input.Trim().Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Au revoir !");
        break;
    }

    var resultat = faq.RechercherMeilleureReponse(input).FirstOrDefault();

    if (resultat.Key != null)
    {
        Console.WriteLine("Bot : " + resultat.Value);
    }
    else
    {
        Console.WriteLine("Bot : Je n'ai pas compris votre demande. Transfert vers un conseiller.");
    }

    Console.WriteLine("\n\nPosez-moi votre question ou tapez /exit pour quitter :");
}


public static class DictionaryExtensions
{
    public static IEnumerable<KeyValuePair<string, string>> RechercherMeilleureReponse(
        this Dictionary<string, string> dict, 
        string input)
    {
        // 1. Découpe la saisie en mots (en ignorant les espaces et la ponctuation basique)
        var mots = input.Split(new[] { ' ', '?', '!', ',', '.', '\'' }, StringSplitOptions.RemoveEmptyEntries)
                        .Where(m => m.Length > 2) // Ignore les petits mots comme "un", "le", "de"
                        .ToArray();

        if (!mots.Any()) return Enumerable.Empty<KeyValuePair<string, string>>();

        // 2. Calcule un score pour chaque entrée de la FAQ
        return dict
            .Select(kvp => new
            {
                Entree = kvp,
                // Compte combien de mots de l'utilisateur apparaissent dans la clé (ou la valeur)
                Score = mots.Count(mot => 
                    kvp.Key.Contains(mot, StringComparison.OrdinalIgnoreCase) || 
                    kvp.Value.Contains(mot, StringComparison.OrdinalIgnoreCase))
            })
            .Where(x => x.Score > 0) // Garde uniquement les entrées avec au moins 1 mot trouvé
            .OrderByDescending(x => x.Score) // Trie du meilleur score au plus faible
            .Select(x => x.Entree);
    }
}

