// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
using System.Data;
using System.Diagnostics;

using System.IO;
//Console.WriteLine("Hello, World!");

//Console clear
void Clear()
{ Console.Clear(); }

bool Escape = true;
int Spieler12 = 1;
int Spieler13 = 1;

//Menu
const string modi = ("\nHauptmenu\n\n\n1 = Spiel\n\n2 = Spieler\n\n3 = Musik\n\n4 = Challenge\n\nesc = Beenden");


//Arrays

List<string> Spieler = new();
//Spieler.Add("");

if (File.Exists("Spieler.txt"))
{
    Spieler = new List<string>(File.ReadAllLines("Spieler.txt"));
}


List<string> Musik = new();
//Musik.Add("");

if (File.Exists("Musik.txt"))
{
    Musik = new List<string>(File.ReadAllLines("Musik.txt"));
}


List<string> Spiele = new();
//Musik.Add("");

if (File.Exists("Spiele.txt"))
{
    Spiele = new List<string>(File.ReadAllLines("Spiele.txt"));
}


List<string> Challenges = new();
//Musik.Add("");

if (File.Exists("Challenges.txt"))
{
    Challenges = new List<string>(File.ReadAllLines("Challenges.txt"));
}





//Static
//Spieler
List<string> AllSpieler()
{
    bool Bearbeitung = true;
    do
    {
        Clear();
        Console.WriteLine("\nSpieler\n");
        for (int i = 0; i < Spieler.Count; i++)
        {
            Console.WriteLine(i+1 + " "+Spieler[i] + "\n");
        }
        try
        {
            Console.WriteLine("1 = Spieler Hinzufügen\n\n2 = Spieler entfernen\n\n3 = Speichern");
            //int Modus = Convert.ToInt32(Console.ReadLine());
            ConsoleKeyInfo taste = Console.ReadKey(true);
            switch (taste.Key)//(Modus)
            {
                case ConsoleKey.D1:

                    Console.WriteLine("Geben sie den Namen des Neuen Spielers ein");
                    string name = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Spieler.Add("Spieler " + Spieler12++);
                    }
                    else
                    {
                        Spieler.Add(name);
                    }
                    break;

                case ConsoleKey.D2:
                    Console.WriteLine("Welcher Spieler möchten Sie entfernen?  (Nummer eingeben !)");
                    int Player = Convert.ToInt32(Console.ReadLine());
                    if (Spieler.Count > 0 && Player <= Spieler.Count)
                    {
                        Spieler.RemoveAt(Player - 1);
                    }
                    else
                    {
                        Console.WriteLine("Geben sie die Nummer eines Existierenden Spielers ein!");
                    }
                        break;

                case ConsoleKey.D3:
                    File.WriteAllLines("Spieler.txt", Spieler);
                    Bearbeitung = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe!");
                    break;
            }
        }
        catch { Console.WriteLine("Ungültige Eingabe!"); }
    } while (Bearbeitung);
    return Spieler;
}

//Challenges berarbeitung
List<string> AllChallenge()
{
    bool Bearbeitung = true;

    do
    {
        Clear();
        Console.WriteLine("\nChallenge\n");
        for (int i = 0; i < Challenges.Count; i++) 
        {
            Console.WriteLine(i+1 + " "+Challenges[i]+"\n");
        }
        try
        {
            Console.WriteLine("1 = Challenge Hinzufügen\n\n2 = Challenge Entfernen\n\n3 = Challenge Speichern");
            ConsoleKeyInfo Taste = Console.ReadKey(true);
            switch (Taste.Key)
            {
                case (ConsoleKey.D1):
                    Console.WriteLine("Geben Sie die Neue Challenge ein");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {}
                    else
                    {
                        Challenges.Add(name);
                    }
                    break;

                case (ConsoleKey.D2):
                    Console.WriteLine("Welche Challenge möchten Sie entfernen ?");
                    int Challenge = Convert.ToInt32(Console.ReadLine());
                    if (Challenges.Count > 0 && Challenge <= Challenges.Count)
                    {
                        Challenges.RemoveAt(Challenge - 1);
                    }
                    else
                    {
                        Console.WriteLine("Geben sie die Nummer einer Existierenden Challenge ein!");
                    }
                    break;
                    

                case (ConsoleKey.D3):
                    File.WriteAllLines("Challenges.txt", Challenges);
                    Bearbeitung = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe");
                    break;


            }

        }
        catch
        {
            Console.WriteLine("Ungültige Eingabe !");
        }


    } while (Bearbeitung);


    return Challenges;
}

List<string> AllChallenge2()
{
    bool Bearbeitung = true;

    do
    {
        
        Console.WriteLine("\nChallenge\n");
        for (int i = 0; i < Challenges.Count; i++)
        {
            Console.WriteLine(i + 1 + " " + Challenges[i] + "\n");
        }
        try
        {
            Console.WriteLine("1 = Challenge Hinzufügen\n\n2 = Challenge Entfernen\n\n3 = Challenge Speichern");
            ConsoleKeyInfo Taste = Console.ReadKey(true);
            switch (Taste.Key)
            {
                case (ConsoleKey.D1):
                    Console.WriteLine("Geben Sie die Neue Challenge ein");
                    if (String.IsNullOrWhiteSpace(Console.ReadLine()))
                    {}
                    else
                    {
                        Challenges.Add(Console.ReadLine());
                    }
                    break;

                case (ConsoleKey.D2):
                    Console.WriteLine("Welche Challenge möchten Sie entfernen ?");
                    int Challenge = Convert.ToInt32(Console.ReadLine());
                    if(Challenges.Count > 0 && Challenge <= Challenges.Count)
                    {
                        Challenges.RemoveAt(Challenge - 1);
                    }
                    else
                    {
                        Console.WriteLine("Geben sie die Nummer einer Existierenden Challenge ein!");
                    }
                    break;

                case (ConsoleKey.D3):
                    File.WriteAllLines("Challenges.txt", Challenges);
                    Bearbeitung = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe");
                    break;


            }

        }
        catch
        {
            Console.WriteLine("Ungültige Eingabe !");
        }

        Clear();
    } while (Bearbeitung);


    return Challenges;
}
//Chalenge Spielen

    void PlayChallenge()
    {

        ChallengeAusführen();
        bool Challenge = true;
        do
        {


            try
            {




                Console.WriteLine("\n1 = Neue Challenge\n\n2= Challenge Menu\n");
                ConsoleKeyInfo Taste = Console.ReadKey(true);
                switch (Taste.Key)
                {
                    case ConsoleKey.D1:
                        ChallengeAusführen();
                        break;

                    case ConsoleKey.D2:
                        Challenge = false;
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe");
                        break;
                }

            }
            catch
            {
                Console.WriteLine("Ungültige Eingabe");
            }


        } while (Challenge);

    }


    void ChallengeAusführen()
    {
        Clear();
        if (Challenges.Count > 0)
        {
            if (Spieler.Count > 0)
            {
                ChallengeSpieler();
            }
            else
            {
                ChallengeOnly();
            }
        }
        else
        {
            Console.WriteLine("Sie haben noch keine Challenge hinzugefügt bitte machen sie das zuerst");
            AllChallenge2();
        }
    }

    void ChallengeOnly()
    {
        Clear();
        Random Challeng = new Random();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ihre Challenge ist " + Challenges[Challeng.Next(Challenges.Count)] + "\n");
        Console.ResetColor();
    }

    void ChallengeSpieler()
    {
        Clear();
        Random Challeng = new Random();
        Random Player = new Random();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(Spieler[Player.Next(Spieler.Count)] + " ihre Challenge ist " + Challenges[Challeng.Next(Challenges.Count)] + "\n");
        Console.ResetColor();

    }

    // Challenge
    void RunChallenge()
    {
        bool Challenge = true;
        do
        {
            Clear();
            try
            {
                Console.WriteLine("Sie haben sich für den Modus Challenge entschieden was wollen sie nun machen\n\n1 = Spieler Hinzufügen\n\n2 = Challenge Hinzufügen\n\n3 = Zufalls Challenge Starten\n\n4 = Zurück zur Auswahl");
                //int Auswal = Convert.ToInt32(Console.ReadLine());
                ConsoleKeyInfo Taste = Console.ReadKey(true);

                switch (Taste.Key)
                {
                    case ConsoleKey.D1:
                        AllSpieler();

                        break;
                    case ConsoleKey.D2:
                        AllChallenge();

                        break;

                    case ConsoleKey.D3:
                        PlayChallenge();
                        break;

                    case ConsoleKey.D4:
                        Challenge = false;
                        break;



                    default:
                        Console.WriteLine("Ungültige Eingabe");
                        break;

                }
            }
            catch { Console.WriteLine("Ungültige Eingabe"); }

        } while (Challenge);
    }


    // Spiele Hinzufügen
List<string> AllGames()
{

    bool Bearbeitung = true;
    do
    {
        Clear();

        Console.WriteLine("Spiele\n");
        for (int i = 0; i < Spiele.Count; i++)
        {
            Console.WriteLine("\n" + (i + 1) + " " + Spiele[i]);
        }
        Console.WriteLine("\n1 = Spiel Hinzufügen\n\n2 = Spiel Entfernen\n\n3 = Spiele Speichern");
        ConsoleKeyInfo taste = Console.ReadKey(true);

        switch (taste.Key)
        {
            case ConsoleKey.D1:
                Console.WriteLine("Geben sie den Namen des Spiels ein");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Ungültige Eingabe!");

                }
                else
                {
                    Spiele.Add(name);
                }


                break;

            case ConsoleKey.D2:
                Console.WriteLine("Welches Spiel wollen sie entfernen ?        \n(Nummer eingeben !)");
                int games = Convert.ToInt32(Console.ReadLine());
                if (Spiele.Count > 0 && games <= Spiele.Count)
                {
                    Spiele.RemoveAt(games - 1);
                }
                else
                {
                    Console.WriteLine("Geben sie die Nummer eines Existierendes Spieles ein!");
                }


                    break;

            case ConsoleKey.D3:

                File.WriteAllLines("Spiele.txt", Spiele);
                Bearbeitung = false;

                break;


            default:
                Console.WriteLine("Ungültige Eingabe !");

                break;

        }       




    } while (Bearbeitung) ;

    return Spiele;

};

//Spiele Hauptmenu
void SpielRun()
{
    bool Spiel = true;
    do
    {
        Clear();

        Console.WriteLine("1 = Spiele verändern\n\n2 = Random Spiel \n\n3 = Zurück zur Auswahl");
        ConsoleKeyInfo taste = Console.ReadKey(true);

        switch (taste.Key)
        {

            case ConsoleKey.D1:
                AllGames();
                break;

            case ConsoleKey.D2:
                GamePlay();
                break;

            case ConsoleKey.D3:
                Spiel = false;
                break;

        }



    } while (Spiel);
}

//Spiele Zufall
void GamePlay()
{
    bool Play = true;

   

    do
    {
        Clear();

        if (Spiele.Count <= 0)
        {
            Console.WriteLine("Sie müssen zuerst noch ein Spiel Hinzufügen.\n\n1 = Spiel Hinzufügen\n\n2 = Anderer Modus verwenden");
            ConsoleKeyInfo taste = Console.ReadKey(true);
            switch (taste.Key)
            {
                case ConsoleKey.D1:

                    AllGames();
                    break;

                case ConsoleKey.D2:

                    Play = false;
                    break;

                default:
                    Play = false;
                    break;

            }

        }
        else
        {



            Random Game = new Random();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ihr zufälliges ausgeloste spiel ist " + Spiele[Game.Next(Spiele.Count)]);
            Console.ResetColor();

            Console.WriteLine("\n1 = Neues Spiel auslosen\n\n2 = Zurück zur Spiel Auswahl");
            ConsoleKeyInfo taste = Console.ReadKey(true);

            switch (taste.Key)
            {

                case ConsoleKey.D1:

                    Clear();
                    break;

                case ConsoleKey.D2:

                    Play = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe");
                    break;

            }
        }

    }while (Play);


}

//Musik Hauptmenu
void MusicRun()
{
    bool RunM = true;
    
    do
    {
        Clear();

        for (int i = 0; i < Musik.Count; i++)
        {
            Console.WriteLine("\n" + i + " " + Musik[i]);

        }
        Console.WriteLine("\n1 = Musik Hinzufügen\n\n2 = Random Musik\n\n3 = Zurück zur Auswahl");
        ConsoleKeyInfo Taste = Console.ReadKey(true);

        switch (Taste.Key)
        {
            case ConsoleKey.D1:
                AllMusic();
                break;

            case ConsoleKey.D2:
                PlayMusik();
                break;

            case ConsoleKey.D3:
                RunM = false;
                break;

            default:
                Console.WriteLine("Ungültige Eingabe !");
                break;



        }





    } while (RunM);

    


}

//Musik hinzufügen

List<string> AllMusic()
{
    bool Bearbeitung = true;
    do
    {
        Clear();
        for (int i = 0; i < Musik.Count; i++) 
        {
            Console.WriteLine("\n" + i + " " + Musik[i]);

        }
        Console.WriteLine("\n1 = Musik Hinzufügen\n\n2 = Musik Entfernen\n\n3 = Musik Speichern");
        ConsoleKeyInfo Taste = Console.ReadKey(true);

        switch (Taste.Key)
        {
            case ConsoleKey.D1:
                Console.WriteLine("Welches Lied wollen sie Hinzufügen ?");
                string Musik1 = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(Musik1))
                {
                    Console.WriteLine("Ungültige Eingabe !");

                }
                else
                {
                    Musik.Add(Musik1);
       
                }
                break;

            case ConsoleKey.D2:
                Console.WriteLine("Welche Musik möchten sie Entfernen?\nZahl eingeben!");

                int Musik2 = Convert.ToInt32(Console.ReadLine());

                if (Musik.Count > 0 && Musik2 <= Musik.Count)
                {
                    Musik.RemoveAt(Musik2 - 1);
                
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe !");

                }
                break;

            case ConsoleKey.D3:
                File.WriteAllLines("Musik.txt",Musik);
                Bearbeitung = false;
                break;

            default:

                Console.WriteLine("Ungültige Eingabe !");
                break;


        }




    } while (Bearbeitung);




    return Musik;
}

//Random Musik

void PlayMusik()
{
    bool MusikPlay = true;

    do
    {

        Clear();

        if (Musik.Count <= 0)
        {
            Console.WriteLine("Sie müssen zuerst noch eie Musik Hinzufügen.\n\n1 = Musik Hinzufügen\n\n2 = Anderer Modus verwenden");
            ConsoleKeyInfo taste = Console.ReadKey();
            switch (taste.Key)
            {
                case ConsoleKey.D1:
                    AllMusic();
                    break;

                case ConsoleKey.D2:
                    MusikPlay = false;
                    break;
                default:
                    MusikPlay = false;
                    break;
            }
        }
        else
        {
            Random MusikR = new Random();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ihre ausgeloste Musik ist " + Musik[MusikR.Next(Musik.Count)]);
            Console.ResetColor();

            Console.WriteLine("\n1 = Neue Musik auslosen\n\n2 = Zurück zur Musik Auswahl");
            ConsoleKeyInfo taste = Console.ReadKey(true);

            switch (taste.Key)
            {
                case ConsoleKey.D1:
                    Clear();
                    break;

                case ConsoleKey.D2:
                    MusikPlay = false;
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe!");
                    break;

            }



        }



    } while (MusikPlay);


}

// Startseite
void Auswahl()
    {
        Clear();
        Console.WriteLine(modi);
        ConsoleKeyInfo taste = Console.ReadKey(true);

        switch (taste.Key)
        {

            case ConsoleKey.D1:

                SpielRun();
                break;

            case ConsoleKey.D2:
                AllSpieler();
                break;

            case ConsoleKey.D3:
                MusicRun();
                break;

            case ConsoleKey.D4:
                RunChallenge();

                break;

            case ConsoleKey.Escape:
                Escape = false;
                break;
        }


    }




Console.ResetColor();
Console.WriteLine("Herzlich Willkommen zu meiner Party App\n");

do
{
    Auswahl();
    //Console.WriteLine(modi);
    //ConsoleKeyInfo taste = Console.ReadKey(true);

    //switch (taste.Key)
    //{

        //case ConsoleKey.D1:

            //break;

        //case ConsoleKey.D2:
            //AllSpieler();
           
        //case ConsoleKey.D3:

            //break;

        //case ConsoleKey.D4:
            //RunChallenge();

            //break;

        //case ConsoleKey.Escape:
            //Escape = false;
            //break;
    //}



} while (Escape == true);
