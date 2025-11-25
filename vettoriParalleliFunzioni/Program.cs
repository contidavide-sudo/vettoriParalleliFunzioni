namespace vettoriParalleliFunzioni
{
    internal class Program
    {
        //Funzione inventario magazzino
        static void Stampa_inventario( string[] prodotti, int[] quantita)
        {
            for(int i = 0; i < prodotti.Length; i++)
            {
                Console.WriteLine("[" + prodotti[i] + "]" + "" + "[" + quantita[i] + "]");
            }
        }

        //Funzione biblioteca digitale

        static void Cerca_libro(string[] tit, string[] aut)
        {
            for (int i = 0; i < tit.Length; i++) { 
            
                Console.WriteLine("[" + tit[i] + "]" + "[" + aut[i] + "]");
            
            }
            
        }

        //Funzione classifica sportiva
        static void Stampa_primo_classificato(string[] atleti, int[] punteggi)
        {
            int punteggioMagg = 0;
            string primoClas = "";

            for( int i = 0;i < atleti.Length; i++)
            {
                if(punteggi[i] > punteggioMagg)
                {
                    punteggioMagg = punteggi[i];

                    primoClas = atleti[i];

                }
            }

            Console.WriteLine("[" + primoClas + "]" + "[" + punteggioMagg + "]"); 
        }
        static void Main(string[] args)
        {
            //inventario magazzino
            string[] prod = { "mela", "banana", "arancia" };
            int[] quan = { 10, 5, 12 };

            Stampa_inventario(prod, quan);

            Console.WriteLine();

            //Biblioteca digitale

            string[] titoli = { "Il nome della rosa", "1984", "Harry Potter" };
            string[] autori = { "Umberto Eco", "George Orwell", "J.K. Rowling" };

            Cerca_libro(titoli, autori);

            Console.WriteLine();

            //Classifica sportiva

            string[] nomi = { "Anna", "Luigi", "Marco" };
            int[] punt = { 15, 20, 18 };

            Stampa_primo_classificato(nomi, punt);

        }
    }
}
