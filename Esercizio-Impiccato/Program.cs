namespace Esercizio_Impiccato
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // array parole possibili
            string[] animali = { "gatto", "cane", "elefante", "tigre", "leone" };
            string[] paesi = { "italia", "francia", "germania", "spagna", "brasile" };
            string[] film = { "titanic", "avatar", "gladiatore", "rocky" };
            string[] sport = { "calcio", "tennis", "basket", "nuoto", "rugby" };

            //chiedo categoria utente
            Console.WriteLine("Scegli la categoria:");
            Console.WriteLine("1 = Animali");
            Console.WriteLine("2 = Paesi");
            Console.WriteLine("3 = Film");
            Console.WriteLine("4 = Sport");

            string[] elencoParole = new string[0];

            int sceltaCat = Convert.ToInt32(Console.ReadLine());

            if (sceltaCat == 1)
            {
                elencoParole = animali;
            }
            else if (sceltaCat == 2)
            {
                elencoParole = paesi;
            }
            else if (sceltaCat == 3)
            {
                elencoParole = film;
            }
            else if (sceltaCat == 4)
            {
                elencoParole = sport;
            }
            else
            {
                Console.WriteLine("Scelta non valida");
               
            }

            // Scelta difficoltà
            Console.WriteLine("Scegli la difficoltà:");
            Console.WriteLine("1 = Facile (10 tentativi)");
            Console.WriteLine("2 = Media (7 tentativi)");
            Console.WriteLine("3 = Difficile (5 tentativi)");

            int massimoTentativi = 0;

            // imput quello che scrive il giocatore
            int sceltaDifficolta = Convert.ToInt32(Console.ReadLine());

            // In base a quello che sceglie cambio i tentativi che c'ha
            if (sceltaDifficolta == 1)
            {
                massimoTentativi = 10;
            }
            else if (sceltaDifficolta == 2)
            {
                massimoTentativi = 7;
            }
            else if (sceltaDifficolta == 3)
            {
                massimoTentativi = 5;
            }
            else
            {
                // Se sbaglia 
                Console.WriteLine("Scelta non valida");
                massimoTentativi = 0;//finisce gioco 
            }

            //  indice array casuale per scegliere parola random
            Random generatoreCasuale = new Random();
            string parolaSegreta = elencoParole[generatoreCasuale.Next(elencoParole.Length)];

            // Creo i trattini tipo -
            string trattini = new string('-', parolaSegreta.Length);

            string lettereInserite = ""; // x lettere già usate
            int tentativiRimasti = massimoTentativi;
            bool parolaIndovinata = false;
            bool vuoleUscire = false;

            // Ciclo 
            while (tentativiRimasti > 0 && parolaIndovinata == false && vuoleUscire == false)
            {
                Console.WriteLine("Parola: " + trattini);
                Console.WriteLine("Lettere inserite: " + lettereInserite);
                Console.WriteLine("Tentativi rimasti: " + tentativiRimasti);
                Console.WriteLine();
                Console.WriteLine("Premi 1 per inserire una lettera");
                Console.WriteLine("Premi 2 per uscire dal gioco");
                Console.WriteLine();

                string scelta = Console.ReadLine();///imput scelta andare avanti o uscire

                if (scelta == "2")
                {
                    vuoleUscire = true;//se il valore e true esce dal gioco
                }
                else if (scelta == "1")
                {
                    Console.Write("Inserisci una lettera: ");
                    string lettera = Console.ReadLine().ToLower();//caratteri minuscioli

                    // Se scrive più di una lettera 
                    if (lettera.Length != 1)
                    {
                        Console.WriteLine("Devi inserire solo una lettera!");
                    }
                    else
                    {
                        char carattereInserito = lettera[0];

                        // Controllo se aveva già scritto quella lettera
                        if (lettereInserite.Contains(carattereInserito))
                        {
                            Console.WriteLine("Hai già inserito questa lettera!");
                        }
                        else
                        {
                            lettereInserite += carattereInserito + " ";

                            bool letteraTrovata = false;

                            // conveto la parola in array così la poosso modificarla
                            char[] array = trattini.ToCharArray();

                            for (int i = 0; i < parolaSegreta.Length; i++)
                            {
                                if (parolaSegreta[i] == carattereInserito)
                                {
                                    // Se trovo la lettera la sostituisco ai trattini
                                    array[i] = carattereInserito;
                                    letteraTrovata = true;
                                }
                            }

                            // stringa aggiornata
                            trattini = new string(array);

                            //  perdo un tentativo
                            if (letteraTrovata == false)
                            {
                                tentativiRimasti = tentativiRimasti - 1;
                            }

                            // Se non ci sono più trattini allora ha vinto
                            if (trattini == parolaSegreta)
                            {
                                parolaIndovinata = true;
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Scelta non valida");
                }

               
            }

            // Fine partita
            if (parolaIndovinata)
            {
                Console.WriteLine("hai indovinato la parola: " + parolaSegreta);

                int punteggioFinale = tentativiRimasti * 10;

                Console.WriteLine("il tuo punteggio è: " + punteggioFinale);
            }
            else if (vuoleUscire==true)
            {
                Console.WriteLine("sei uscito dal gioco.");
            }
            else
            {
                Console.WriteLine("perso!");
            }
        }
    }
}