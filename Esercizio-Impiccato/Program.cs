namespace Esercizio_Impiccato
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] elencoParole = { "casa", "mare", "albero", "scuola", "computer" };

            Console.WriteLine("Scegli la difficoltà:");
            Console.WriteLine("1 = Facile (10 tentativi)");
            Console.WriteLine("2 = Media (7 tentativi)");
            Console.WriteLine("3 = Difficile (5 tentativi)");

            int MassimoTentativi = 0;

            int sceltaDifficolta = Convert.ToInt32(Console.ReadLine());

            if (sceltaDifficolta == 1)
            {
                MassimoTentativi = 10;
            }


            if (sceltaDifficolta == 2)
            {
                MassimoTentativi = 7;
            }

            if (sceltaDifficolta == 3)
            {
                MassimoTentativi = 5;
            }

            Random generatoreCasuale = new Random();
            string parolaSegretaScelta = elencoParole[generatoreCasuale.Next(elencoParole.Length)];

            string Trattini = "";

            for (int i = 0; i < parolaSegretaScelta.Length; i++)
            {
                Trattini += "_";
            }

            string lettereInserite = "";
            int TentativiRimasti = MassimoTentativi;
            bool parolaIndovinata = false;

            while (TentativiRimasti > 0 && parolaIndovinata == false)
            {


            }
        }
    }
}