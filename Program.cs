// char[,] trou0 = new char[,] {{'.','.','.','.','.','.','.'},{'.','.','.','.','.','.','.'},{'.','.','.','.','.','.','.'},{'.','.','.','.','.','.','.'},{'.','.','.','.','.','.','.'}} ; // création trou
// trou0[2,1] = 'A' ; // position astronaute

// // position des rochers pour tester
// trou0[4,1] = '0' ;
// trou0[4,2] = '0' ;
// trou0[3,1] = '0' ;
// trou0[2,2] = '0' ;
// trou0[3,2] = '0' ;
// trou0[4,4] = '0' ;

// test
// test 2
// help

char[,] tuto1 = new char[,] {{'0','.','.','.','.','.','0'},{'0','.','.','.','.','.','0'},{'0','.','.','.','.','.','0'},{'0','.','.','.','.','.','0'},{'0','x','.','.','.','x','0'}} ;
tuto1[4,3] = 'A' ; // position astronaute

char[,] tuto2 = new char[,] {{'.','.','.','.','.','.','.'},{'0','.','.','.','.','.','.'},{'0','x','.','.','.','.','.'},{'0','0','.','.','x','0','0'},{'0','0','0','.','0','0','0'}} ;
tuto2[4,3] = 'A' ; // position astronaute

char[,] tuto3 = new char[,] {{'.','.','.','.','.','.','.'},{'0','.','.','.','.','.','.'},{'0','x','0','.','.','.','.'},{'0','0','0','.','x','0','0'},{'0','0','0','.','0','0','0'}} ;
tuto3[2,1] = 'A' ; // position astronaute

// --------------------------- Définition par l'utilisateur --------------------------//

Console.Write("Quelle sera la largeur du trou ? ");
int largeur = int.Parse(Console.ReadLine());

Console.Write("Quelle sera la hauteur du trou ? ");
int hauteur = int.Parse(Console.ReadLine());

char[,] trou = new char[hauteur, largeur];

for (int i = 0; i < hauteur; i++)
{
    for (int j = 0; j < largeur; j++)
    {
        trou[i, j] = '.';
    }
}

// ------------------------------------------------------------------------------------//

// tracker la position du joueur
int ligne = hauteur - 1 ;
int colonne = largeur/2 ;
trou[ligne, colonne] = 'A';

// Placement des rochers au hasard (1 par ligne)

for(int i=0;i<hauteur;i++){
    Random rnd = new Random() ;
    int hasard = rnd.Next(1,largeur-1) ;
    if(i==hauteur - 1 && hasard == largeur / 2){ // si on est au milieu de la dernière ligne (place de l'astronaute) on relance
        i-- ;
    }
    else
    {
        trou[i, hasard] = '0' ;
    }
}

// Visuel
void Affiche(char[,] grille)
{
    for(int i=0 ; i<hauteur;i++){
	for(int j=0;j<largeur;j++){
		Console.Write(grille[i,j]) ;
        Console.Write(" ") ;
	}
	Console.Write($"\n") ;
    }
}

void Joue(char[,] grille)
{
    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

    if(ligne<4 && keyInfo.Key == ConsoleKey.UpArrow){

        ConsoleKeyInfo keyInf = Console.ReadKey(true);

        int direction = -1 ;

        if(keyInf.Key == ConsoleKey.RightArrow){
            direction = 1 ;
        }

        if(Pousse(grille, ligne, colonne, direction))
        {
            int fond = hauteur - 1 ;
            int col = colonne + 2*direction ;

            for(int i = hauteur - 2; i>ligne ; i--)
            {
                if (grille[i, col]=='0')
                {
                    fond = i ;
                }
            }

            grille[ligne,colonne+1] = '.' ;
            grille[fond, col] = '0' ;
        }
        
    }

    else if (keyInfo.Key == ConsoleKey.RightArrow)
    {
        int direction = 1 ; // savoir où on va pour pas dupliquer les fonctions derrière (mouvement_droit et mouvement_gauche)

        if(ligne == hauteur-1) // division des scénarios (peut pas descendre d'un cran si déjà au fond ni faire de chute mortelle ni pousser de rocher)
        {
            if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne + 1] = 'A' ; // Repositionne le joueur
            grille[ligne, colonne] = '.' ; // Efface la présence précédente
            colonne += 1; // met à jour les coordonnées
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne + 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne += 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }
        }

        else if(ligne == hauteur - 2) // division des scénarios (peut pas faire de chute mortelle avec seulement 1 de hauteur)
        {
            if(Chute(grille, ligne, colonne, direction)){
                grille[ligne + 1, colonne + 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne += 1;
                ligne += 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne + 1] = 'A' ;
            grille[ligne, colonne] = '.' ;
            colonne += 1;
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne + 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne += 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }

        }

        else // division des scénarios
        {
            if (Mort(grille, ligne, colonne, direction))
            {
                grille[ligne, colonne] = '.';
                Console.Write("Vous avez fait une chute mortelle...") ;
                // break ;
            }

            else if(Chute(grille, ligne, colonne, direction)){
                grille[ligne + 1, colonne + 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne += 1;
                ligne += 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne + 1] = 'A' ;
            grille[ligne, colonne] = '.' ;
            colonne += 1;
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne + 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne += 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }
        }
    }

    else if(keyInfo.Key == ConsoleKey.LeftArrow)
    {
        int direction = 0 ; // savoir où on va pour pas dupliquer les fonctions derrière (mouvement_droit et mouvement_gauche)

        if(ligne == hauteur-1) // division des scénarios (peut pas descendre d'un cran si déjà au fond ni faire de chute)
        {
            if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne - 1] = 'A' ;
            grille[ligne, colonne] = '.' ;
            colonne -= 1;
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne - 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne -= 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }
        }

        else if(ligne == hauteur - 2) // division des scénarios (peut pas faire de chute mortelle avec seulement 1 de hauteur)
        {
            if(Chute(grille, ligne, colonne, direction)){
                grille[ligne + 1, colonne - 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne -= 1;
                ligne += 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne - 1] = 'A' ;
            grille[ligne, colonne] = '.' ;
            colonne -= 1;
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne - 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne -= 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }

        }

        else // division des scénarios
        {
            if (Mort(grille, ligne, colonne, direction))
            {
                grille[ligne, colonne] = '.';
                Console.Write("Vous avez fait une chute mortelle...") ;
                // break ;
            }

            if(Chute(grille, ligne, colonne, direction)){
                grille[ligne + 1, colonne - 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne -= 1;
                ligne += 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else if (Mouvement(grille, ligne, colonne, direction)){
            grille[ligne, colonne - 1] = 'A' ;
            grille[ligne, colonne] = '.' ;
            colonne -= 1;
            // Console.Write($"Ligne {ligne}") ;
            // Console.Write($"Colonne {colonne}") ;
            }

            else if (Saut(grille, ligne, colonne, direction))
            {
                grille[ligne - 1, colonne - 1] = 'A' ;
                grille[ligne, colonne] = '.' ;
                colonne -= 1;
                ligne -= 1;
                // Console.Write($"Ligne {ligne}") ;
                // Console.Write($"Colonne {colonne}") ;
            }

            else
            {
                Console.Write("Trop haut !") ;
                Console.Write($"\n") ;
            }
        }
    }

    // else
    // {
    //     break ;
    // }

    // Affiche(grille) ;
    // Console.Write($"\n") ;
    // Console.Write($"\n") ;
}

bool Mouvement(char[,] grille, int lig, int col, int direct)
{
    if(direct == 1)
    {
        if(grille[lig, col + 1] != '0')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }
    else
    {
        if(grille[lig, col - 1] != '0')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }
    
}

bool Saut(char[,] grille, int lig, int col, int direct)
{
    if(direct == 1)
    {
        if(grille[lig - 1, col + 1] != '0')
        {
            return true ;
        }

        else
        {
            return false ;
        }
    }
    else
    {
        if(grille[lig - 1, col - 1] != '0')
        {
            return true ;
        }

        else
        {
            return false ;
        }
    }
    
}

bool Chute(char[,] grille, int lig, int col, int direct)
{
    if (direct == 1)
    {
        if(ligne == hauteur - 2)
        {
            if(grille[lig, col + 1] != '0' && grille[lig + 1, col + 1] == '.')
            {
                return true ;
            }

            else
            {
                return false ;
            }
        }

        else
        {
            if(grille[lig, col + 1] == '.' && grille[lig + 1, col + 1] == '.' && grille[lig + 2, col + 1] == '0')
            {
                return true ;
            }

            else
            {
                return false ;
            }   
        }
    }
    else
    {
        if(ligne == hauteur - 2)
        {
            if(grille[lig, col - 1] != '0' && grille[lig + 1, col - 1] == '.')
            {
                return true ;
            }

            else
            {
                return false ;
            }
        }

        else
        {
            if(grille[lig, col - 1] == '.' && grille[lig + 1, col - 1] == '.' && grille[lig + 2, col - 1] == '0')
            {
                return true ;
            }

            else
            {
                return false ;
            }   
        }
    }
    
}

bool Mort(char[,] grille, int lig, int col, int direct)
{
    if(direct == 1)
    {
        if(grille[lig, col + 1] == '.' && grille[lig + 1, col + 1] == '.' && grille[lig + 2, col + 1] == '.')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }

    else
    {
        if(grille[lig, col - 1] == '.' && grille[lig + 1, col - 1] == '.' && grille[lig + 2, col - 1] == '.')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }
    
}

bool Pousse(char[,] grille, int lig, int col, int direct)
{
    if(direct == 1)
    {
        if(grille[lig, col + 1] == '0' && grille[lig + 1, col + 2] == '.')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }
    else
    {
        if(grille[lig, col - 1] == '0' && grille[lig + 1, col - 2] == '.')
        {
            return true ;
        }
        else
        {
            return false ;
        }
    }
}

// Mouvement des rochers existants + 1 nouveau 

void Gravite(char[,] grille, int lig){

    for(int i=hauteur-1; i>0; i--){ // parcours du bas vers le haut pour ne pas faire descendre plusieurs fois le même caillou
        for(int j=1; j<largeur - 1; j++){

            if(grille[i,j] == '.' && grille[i-1,j] == '0'){ // si l'emplacement est vide mais qu'un rocher va tomber là
                grille[i,j] = '0';
                grille[i-1,j] = '.'; // on efface le rocher 
            }

            else if(grille[i,j] == 'A' && grille[i-1,j] == '0'){ // si le rocher va écraser le joueur
                grille[i,j] = '0';
                grille[i-1,j] = '.';
            }
        }
    }

    Random rnd1 = new Random() ;
    int nouveau = rnd1.Next(1,largeur-1) ;
    if(lig == 1)
    {
        while(nouveau == colonne){ // pour ne pas le faire tomber sur la tête du joueur au dernier moment
        Random rnd2 = new Random() ;
        nouveau = rnd2.Next(1,largeur-1) ;
        }
    }
    
    grille[0,nouveau] = '0' ;
}

void Tuto1(char[,] grille)
{
    Console.Write("Déplacez-vous avec les flèches gauche et droite pour récupérer les x sur le plateau.") ;
    Console.Write($"\n") ;
    Affiche(grille) ;
    Console.Write($"\n") ;
    while(grille[4,1] == 'x' || grille[4,5] == 'x')
    {
        Console.Write($"\n") ;
        Console.Write($"\n") ;
        Joue(grille) ;
        Affiche(grille) ;
    }
}

//Tuto1(tuto1) ;

void Tuto2(char[,] grille)
{
    Console.Write("Déplacez-vous avec les flèches gauche et droite pour récupérer les x sur le plateau. Vous pouvez escalader les météores mais seulement d'1 hauteur.") ;
    Console.Write($"\n") ;
    Affiche(grille) ;
    Console.Write($"\n") ;
    Console.Write($"\n") ;
    while(grille[2,1] == 'x' || grille[3,2] == 'x' || grille[3,4] == 'x' || grille[2,5] == 'x')
    {
        Console.Write($"\n") ;
        Console.Write($"\n") ;
        Joue(grille) ;
        Affiche(grille) ;
    }
}

//Tuto2(tuto2) ;

void Tuto3(char[,] grille)
{
    Console.Write("Vous pouvez pousser un météore dans le vide pour dégager le passage : appuyer sur la flèche du haut, puis sur la flèche de droite ou de gauche suivant votre position par rapport au rocher.") ;
    Console.Write($"\n") ;
    Affiche(grille) ;
    Console.Write($"\n") ;
    Console.Write($"\n") ;
    while(grille[4,3] != '0')
    {
        Console.Write($"\n") ;
        Console.Write($"\n") ;
        Joue(grille) ;
        Affiche(grille) ;
    }
}

// Tuto3(tuto3) ;
// Affiche(trou);
// Console.Write($"\n") ;
// Joue(trou) ;

void Test(char[,] grille)
{
    Affiche(grille);
    while (grille[ligne, colonne] == 'A' && ligne != 0)
    {
        Console.Write($"\n") ;
        Console.Write("-------------------------------------------") ;
        Console.Write($"\n") ;
        Console.Write($"\n") ;
        Joue(grille);
        Gravite(grille, ligne);
        Affiche(grille);
    }
    if(ligne == 0)
    {
        Console.Write($"\n") ;
        Console.Write("Félicitations vous vous êtes échappé.e !") ;
    }
    else
    {
        Console.Write($"\n") ;
        Console.Write("Vous avez trouvé la mort...") ;
    }
}

Test(trou) ;