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
        static void Main(string[] args)
        {
            //inventario magazzino
            string[] prod = { "mela", "banana", "arancia" };
            int[] quan = { 10, 5, 12 };

            Stampa_inventario(prod, quan);

            //Biblioteca digitale

            string[] titoli = { "Il nome della rosa", "1984", "Harry Potter" };
            string[] autori = { "Umberto Eco", "George Orwell", };


        }
    }
}
