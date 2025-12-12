using System;
#nullable disable // dissimule les warnings de la console
namespace Sudoku{
    class Jeu_Sudoku{
        public static int meilleurScore = int.MaxValue;
        public static void Main(){
            Console.WriteLine("Bienvenue dans le jeu de Sudoku, les règles sont simples: \n");
            Console.WriteLine("- Vous devez choisir des nombres entre 1 et 9 ");
            Console.WriteLine("- Un même nombre ne peut être répété dans la même ligne ou la même colonne ");

            var (tableau, solution) = ChoisirSudoku();
            Jeu(tableau, solution);
        }

        /* ===========================================================
                        CHOIX DU NIVEAU SUDOKU
           =========================================================== */
        public static (string[,], string[,]) ChoisirSudoku(){
            while (true){
                Console.WriteLine("\nChoisissez un Sudoku prérempli :");
                Console.WriteLine("1 - Sudoku Facile");
                Console.WriteLine("2 - Sudoku Moyen");
                Console.WriteLine("3 - Sudoku Difficile");
                Console.Write("Votre choix : ");
                string choix = Console.ReadLine();

        // vu que nous avons rien choisi, les variables sont null
                string[,] tableau = null;  
                string[,] solution = null;
                string niveau = "";


        // suite à une sélection de niveau, on appelle les fonctions correspondantes (tableau et solution) mais seront exécuté qu'une fois la confirmation faite (rien ne pourra compléter le tableau)
                switch(choix){
                    case "1":
                        tableau = Sudoku_Facile();
                        solution = Solution_Facile();
                        niveau = "Facile";
                        break;
                    case "2":
                        tableau = Sudoku_Moyen();
                        solution = Solution_Moyen();
                        niveau = "Moyen";
                        break;
                    case "3":
                        tableau = Sudoku_Difficile();
                        solution = Solution_Difficile();
                        niveau = "Difficile";
                        break;
                    default:
                        Console.WriteLine("Choix invalide. Réessayez.");
                        continue;
                }

                // Afficher le tableau avant confirmation
                Console.WriteLine($"\nAperçu du Sudoku {niveau} :");
                AfficherSudoku(tableau);

                Console.Write($"\nConfirmez-vous ce choix ? (oui/non) : ");
                string conf = Console.ReadLine().ToLower();
                if (conf == "oui" || conf == "yes" || conf == "y"){
                    return (tableau, solution);
                } else {
                    Console.WriteLine("Choix annulé, veuillez choisir à nouveau.");
                }
            }
        }

        /* ===========================================================
                        SUDOKU PRÉREMPLIS DES NIVEAUX
         =========================================================== */
        public static string[,] Sudoku_Facile(){
            return new string[,]{
                {"5","3","_","_","7","_","_","_","_"},
                {"6","_","_","1","9","5","_","_","_"},
                {"_","9","8","_","_","_","_","6","_"},
                {"8","_","_","_","6","_","_","_","3"},
                {"4","_","_","8","_","3","_","_","1"},
                {"7","_","_","_","2","_","_","_","6"},
                {"_","6","_","_","_","_","2","8","_"},
                {"_","_","_","4","1","9","_","_","5"},
                {"_","_","_","_","8","_","_","7","9"}
            };
        }

        public static string[,] Sudoku_Moyen(){
            return new string[,]{
                {"_","2","_","_","_","7","_","9","_"},
                {"_","_","6","_","_","_","_","_","_"},
                {"7","_","_","4","_","_","_","_","3"},
                {"_","_","_","_","6","_","_","_","_"},
                {"_","_","4","9","_","3","1","_","_"},
                {"_","_","_","_","8","_","_","_","_"},
                {"3","_","_","_","_","6","_","_","5"},
                {"_","_","_","_","_","_","8","_","_"},
                {"_","9","_","1","_","_","_","6","_"}
            };
        }

        public static string[,] Sudoku_Difficile(){
            return new string[,]{
                {"_","_","_","_","_","_","8","_","_"},
                {"_","_","_","_","_","3","_","_","_"},
                {"_","_","1","_","2","_","_","_","_"},
                {"_","_","_","5","_","_","_","_","_"},
                {"_","9","_","_","_","_","_","4","_"},
                {"_","_","_","_","_","7","_","_","_"},
                {"_","_","_","_","6","_","1","_","_"},
                {"_","_","_","3","_","_","_","_","_"},
                {"_","_","5","_","_","_","_","_","_"}
            };
        }

        /* ===========================================================
                    SOLUTIONS DE TOUS LES SUDOKUS
           =========================================================== */
        public static string[,] Solution_Facile(){
            return new string[,]{
                {"5","3","4","6","7","8","9","1","2"},
                {"6","7","2","1","9","5","3","4","8"},
                {"1","9","8","3","4","2","5","6","7"},
                {"8","5","9","7","6","1","4","2","3"},
                {"4","2","6","8","5","3","7","9","1"},
                {"7","1","3","9","2","4","8","5","6"},
                {"9","6","1","5","3","7","2","8","4"},
                {"2","8","7","4","1","9","6","3","5"},
                {"3","4","5","2","8","6","1","7","9"}
            };
        }

        public static string[,] Solution_Moyen(){
            return new string[,]{
                {"1","2","3","6","5","7","4","9","8"},
                {"4","7","6","9","2","8","5","3","1"},
                {"7","5","9","4","1","3","6","8","2"},
                {"2","3","1","5","6","4","9","7","8"},
                {"6","8","4","9","7","3","1","5","2"},
                {"9","1","5","2","8","1","7","4","6"},
                {"3","4","7","1","9","6","2","8","5"},
                {"5","6","2","7","3","9","8","1","4"},
                {"8","9","8","1","4","2","3","6","7"}
            };
        }

        public static string[,] Solution_Difficile(){
            return new string[,]{
                {"1","2","3","4","5","6","8","7","9"},
                {"4","5","6","7","9","3","2","1","8"},
                {"8","7","1","9","2","4","5","3","6"},
                {"3","6","4","5","8","2","7","9","1"},
                {"5","9","2","1","7","8","6","4","3"},
                {"7","1","8","3","6","7","9","5","2"},
                {"2","3","9","8","6","5","1","4","7"},
                {"6","4","5","3","1","9","4","8","2"},
                {"9","8","7","2","4","1","3","6","5"}
            };
        }

        /* ===========================================================
                             AFFICHAGE DU TABLEAU DE SUDOKU 
         =========================================================== */
        public static void AfficherSudoku(string[,] tableau){
            for (int i = 0; i < 9; i++){
                for (int j = 0; j < 9; j++){
                    Console.Write(tableau[i,j] + " ");
                    if ((j + 1) % 3 == 0 && j < 8) Console.Write("| ");
                }
                Console.WriteLine();
                if ((i + 1) % 3 == 0 && i < 8) Console.WriteLine("------+-------+------");
            }
        }

        /* ===========================================================
                    JEU AVEC VÉRIFICATION STRICTE
         =========================================================== */
        public static string[,] Jeu(string[,] tableau, string[,] solution){
            int coup = 0;
            while(true){
                Console.WriteLine("\nSudoku actuel :\n");

                for(int i = 0; i < 9; i++){
                    for(int j = 0; j < 9; j++){
                        Console.Write(tableau[i,j] + " ");
                        if ((j + 1) % 3 == 0 && j < 8) Console.Write("| ");
                    }
                    Console.WriteLine();
                    if ((i + 1) % 3 == 0 && i < 8) Console.WriteLine("------+-------+------");
                }
                Console.WriteLine("\nVous avez joué " + coup + " coup(s) !");

            // conditions pour vérifier les valeurs qui seront insérées
            int ligne;
            while (true)
            {
                Console.Write("\nChoisissez une ligne (1-9) : ");
                string input = Console.ReadLine();

                // Vérifie que la saisie n'est pas vide et que tous les caractères sont des chiffres
                if (input != "" && input.Length == 1 && input[0] >= '1' && input[0] <= '9'){
                    ligne = int.Parse(input);
                    break;
                }
                Console.WriteLine("Entrée invalide, veuillez saisir un nombre entre 1 et 9.");
            }

            int colonne;
            while (true)
            {
                Console.Write("Choisissez une colonne (1-9) : ");
                string input = Console.ReadLine();

                if (input != "" && input.Length == 1 && input[0] >= '1' && input[0] <= '9'){
                    colonne = int.Parse(input);
                    break;
                }
                Console.WriteLine("Entrée invalide, veuillez saisir un nombre entre 1 et 9.");
            }

            if(tableau[ligne-1,colonne-1] != "_"){
                Console.WriteLine("Cette case est déjà remplie !");
                continue;
            }
            int val; 

            while (true)
            {
                Console.Write("Choisissez un nombre (1-9) : ");
                string input = Console.ReadLine();

                if (input != "" && input.Length == 1 && input[0] >= '1' && input[0] <= '9')
                {
                    val = int.Parse(input); 
                    break;
                }
                Console.WriteLine("Entrée invalide, veuillez saisir un nombre entre 1 et 9.");
            }

            // Vérification stricte par rapport à la solution
            if(val.ToString() != solution[ligne-1,colonne-1]){
                Console.WriteLine("Mauvais chiffre ! Essayez encore.");
                coup++;
                continue;
            } else {
                Console.WriteLine("Vous avez choisi le bon chiffre! Continuez !");
                coup++;
            }

            tableau[ligne-1,colonne-1] = val.ToString();

            // Vérifie si c'est complet
            bool rempli = true;
            for(int i = 0; i < 9; i++){
                for(int j = 0; j < 9; j++){
                    if(tableau[i,j] == "_") rempli = false;
                }
            }
            
           if (rempli)
        {
            Console.WriteLine("\n Le tableau a été complété en " + coup + " coups !");

            // Mise à jour du meilleur score
            if (coup < meilleurScore)
            {
                meilleurScore = coup;
                Console.WriteLine("🏆 Nouveau record battu ! Meilleur score : " + meilleurScore + " coups.");
            }
            else
            {
                Console.WriteLine("Meilleur score actuel : " + meilleurScore + " coups.");
            }

            Console.Write("\nVeux-tu rejouer ? (oui/non) : ");
            string reponse = Console.ReadLine().ToLower();

            if (reponse == "oui" || reponse == "yes" || reponse == "y")
            {
                Main(); 
            }
            else
            {
                Console.WriteLine("Merci d'avoir joué à notre jeu, nous serons ravis de vous revoir.");
            }

            break;
                 }      
                }    
                 return tableau;
           
            }

        /* ===========================================================
                    INITIALISATION TABLEAU VIDE
         =========================================================== */

        public static string[,] Start(){
            string[,] tableau = new string[9,9];
            for(int i=0;i<9;i++){
                for(int j=0;j<9;j++){
                    tableau[i,j] = "_";
                }
            }
            return tableau;
        }        
    }
}
