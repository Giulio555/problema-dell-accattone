using System;

class Program
{
    static void Main()
    {
        double totale = 0;
        int numeroMonete = 0;

        Console.WriteLine("L'accattone accetta solo monete (massimo 2 euro).");
        Console.WriteLine("Raggiungi 5,00€ per offrirgli la colazione.\n");

        while (totale < 5.0)
        {
            Console.Write("Inserisci moneta: ");
            string input = Console.ReadLine();

            if (double.TryParse(input, out double moneta))
            {
                // Controllo: la moneta deve essere valida (max 2€ e positiva)
                if (moneta > 2.0)
                {
                    Console.WriteLine("Errore: Non esistono monete più grandi di 2 euro!");
                }
                else if (moneta <= 0)
                {
                    Console.WriteLine("Errore: Devi inserire un valore positivo!");
                }
                else
                {
                    totale += moneta;
                    numeroMonete++;
                    // Arrotondiamo a 2 decimali per evitare errori di calcolo dei double
                    totale = Math.Round(totale, 2);
                    Console.WriteLine($"Ricevuti {moneta}€. Totale attuale: {totale:0.00}€");
                }
            }
            else
            {
                Console.WriteLine("Errore: Formato non valido. Usa la virgola per i decimali (es: 0,50).");
            }
        }

        Console.WriteLine("\n*** OBIETTIVO RAGGIUNTO! ***");
        Console.WriteLine($"Hai raccolto {totale:0.00}€ con {numeroMonete} monete.");
    }
}
