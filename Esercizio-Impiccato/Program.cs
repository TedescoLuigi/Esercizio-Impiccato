namespace Esercizio_Impiccato
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // array parole possibili
            string[] animali = { "gatto", "cane", "elefante", "tigre", "leone" };
            string[] paesi = { "italia", "francia", "germania", "spagna", "brasile" };
            string[] film = { "titanic", "avatar", "gladiatore", "inception", "rocky" };
            string[] sport = { "calcio", "tennis", "basket", "nuoto", "rugby" };

            //chiedo categoria utente
            Console.WriteLine("Scegli il tema:");
            Console.WriteLine("1 = Animali");
            Console.WriteLine("2 = Paesi");
            Console.WriteLine("3 = Film");
            Console.WriteLine("4 = Sport");

            string[] elencoParole = new string[0];

            int sceltaTema = Convert.ToInt32(Console.ReadLine());

            if (sceltaTema == 1)
            {
                elencoParole = animali;
            }
            else if (sceltaTema == 2)
            {
                elencoParole = paesi;
            }
            else if (sceltaTema == 3)
            {
                elencoParole = film;
            }
            else if (sceltaTema == 4)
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

            // Leggo quello che scrive il giocatore
            int sceltaDifficolta = Convert.ToInt32(Console.ReadLine());

            // In base a quello che sceglie cambio i tentativi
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
                massimoTentativi = 0;
            }

            //  indice array casuale per scegliere parola random
            Random generatoreCasuale = new Random();
            string parolaSegretaScelta = elencoParole[generatoreCasuale.Next(elencoParole.Length)];

            // Creo i trattini tipo _ _ _ _
            string trattini = new string('_', parolaSegretaScelta.Length);

            string lettereInserite = ""; // x lettere già usate
            int tentativiRimasti = massimoTentativi;
            bool parolaIndovinata = false;
            bool vuoleUscire = false;

            // Ciclo 
            while (tentativiRimasti > 0 && !parolaIndovinata && !vuoleUscire)
            {
                Console.WriteLine("Parola: " + trattini);
                Console.WriteLine("Lettere inserite: " + lettereInserite);
                Console.WriteLine("Tentativi rimasti: " + tentativiRimasti);
                Console.WriteLine();
                Console.WriteLine("Premi 1 per inserire una lettera");
                Console.WriteLine("Premi 2 per uscire dal gioco");
                Console.WriteLine();

                string scelta = Console.ReadLine();

                if (scelta == "2")
                {
                    vuoleUscire = true;
                }
                else if (scelta == "1")
                {
                    Console.Write("Inserisci una lettera: ");
                    string input = Console.ReadLine().ToLower();

                    // Se scrive più di una lettera 
                    if (input.Length != 1)
                    {
                        Console.WriteLine("Devi inserire solo una lettera!");
                    }
                    else
                    {
                        char carattereInserito = input[0];

                        // Controllo se aveva già scritto quella lettera
                        if (lettereInserite.Contains(carattereInserito))
                        {
                            Console.WriteLine("Hai già inserito questa lettera!");
                        }
                        else
                        {
                            lettereInserite += carattereInserito + " ";

                            bool letteraTrovata = false;

                            // conveto la parola in array così posso modificarla
                            char[] arrayTemporaneo = trattini.ToCharArray();

                            for (int i = 0; i < parolaSegretaScelta.Length; i++)
                            {
                                if (parolaSegretaScelta[i] == carattereInserito)
                                {
                                    // Se trovo la lettera la sostituisco ai trattini
                                    arrayTemporaneo[i] = carattereInserito;
                                    letteraTrovata = true;
                                }
                            }

                            // stringa agg
                            trattini = new string(arrayTemporaneo);

                            //  perdo un tentativo
                            if (letteraTrovata == false)
                            {
                                tentativiRimasti = tentativiRimasti - 1;
                            }

                            // Se non ci sono più trattini allora ha vinto
                            if (trattini == parolaSegretaScelta)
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

                Console.WriteLine();
            }

            // Fine partita
            if (parolaIndovinata)
            {
                Console.WriteLine("Grande! Hai indovinato la parola: " + parolaSegretaScelta);

                int punteggioFinale = tentativiRimasti * 10;

                Console.WriteLine("Il tuo punteggio è: " + punteggioFinale);
            }
            else if (vuoleUscire)
            {
                Console.WriteLine("Sei uscito dal gioco.");
                Console.WriteLine("La parola era: " + parolaSegretaScelta);
            }
            else
            {
                Console.WriteLine("Hai perso!");
                Console.WriteLine("La parola era: " + parolaSegretaScelta);
            }
        }
    }
}