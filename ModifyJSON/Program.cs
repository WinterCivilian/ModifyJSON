using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ModifyJSON
{
    class Program
    {
        // Luokka yksittäiselle sijoitukselle
        public class Investment
        {
            public DateTime Date { get; set; }
            public double Value { get; set; }
        }

        // Luokka koko JSON-tiedoston rakenteelle
        public class InvestmentData
        {
            public List<Investment> Investments { get; set; }
        }

        static void Main(string[] args)
        {
            try
            {
                // Polku tiedostoon
                string jsonPath = "Data/data.json";

                // Lue tiedosto
                string json = File.ReadAllText(jsonPath);

                // Deserialisoi JSON C#-olioiksi
                var investmentData = JsonSerializer.Deserialize<InvestmentData>(json);

                // Tulosta kaikki tiedot
                Console.WriteLine("Sijoitusdata:");
                foreach (var inv in investmentData.Investments)
                {
                    Console.WriteLine($"{inv.Date:dd-MM-yyyy} → {inv.Value:F2}");
                }

                // Esimerkki: hae tietty päivän arvo
                DateTime targetDate = new DateTime(2026, 4, 5);
                var investment = investmentData.Investments
                    .FirstOrDefault(i => i.Date.Date == targetDate.Date);

                if (investment != null)
                {
                    Console.WriteLine($"\nArvo {targetDate:dd-MM-yyyy} → {investment.Value:F2}");
                }
                else
                {
                    Console.WriteLine($"\nTietoa ei löytynyt päivälle {targetDate:dd-MM-yyyy}.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Virhe: " + ex.Message);
            }
        }
    }
}