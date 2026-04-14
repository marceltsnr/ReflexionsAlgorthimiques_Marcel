using System;

namespace exTableaux
{
    class Program
    {
        static void Main(string[] args)
        {
            string continuer;

            do
            {
                Console.Clear();
                Console.WriteLine("=== APPLICATION DE GESTION DE TABLEAU ===");
                Console.WriteLine();

                // Demander le nombre de places
                int nombrePlaces = LireEntier("Combien de places désirez-vous ? ");

                // Préparer le tableau
                int[] tableau = new int[nombrePlaces];

                // Faire remplir le tableau par l'utilisateur
                RemplirTableau(tableau);

                // Concaténer le contenu du tableau dans un string
                string resultat = ConcatenerTableau(tableau);

                // Afficher le string
                Console.WriteLine();
                Console.WriteLine("Contenu concaténé : " + resultat);

                // Demander si on recommence
                Console.WriteLine();
                Console.Write("Voulez-vous recommencer ? (o/n) : ");
                continuer = Console.ReadLine();

            } while (continuer == "o" || continuer == "O");

            Console.WriteLine();
            Console.WriteLine("Au revoir !");
        }

        // Procédure pour lire un entier de manière sécurisée
        static int LireEntier(string message)
        {
            int nombre;
            bool estValide;

            do
            {
                Console.Write(message);
                string saisie = Console.ReadLine();
                estValide = int.TryParse(saisie, out nombre);

                if (!estValide || nombre <= 0)
                {
                    Console.WriteLine("Erreur : veuillez entrer un nombre entier positif.");
                    estValide = false;
                }

            } while (!estValide);

            return nombre;
        }

        // Procédure pour remplir le tableau
        static void RemplirTableau(int[] tableau)
        {
            Console.WriteLine();
            Console.WriteLine("Remplissage du tableau :");

            for (int i = 0; i < tableau.Length; i++)
            {
                tableau[i] = LireEntier("Entrez le nombre pour la case " + (i + 1) + " : ");
            }
        }

        // Procédure pour concaténer le tableau dans un string
        static string ConcatenerTableau(int[] tableau)
        {
            string resultat = "";

            for (int i = 0; i < tableau.Length; i++)
            {
                resultat = resultat + tableau[i];

                // Ajouter un séparateur sauf pour le dernier élément
                if (i < tableau.Length - 1)
                {
                    resultat = resultat + ", ";
                }
            }

            return resultat;
        }
    }
}