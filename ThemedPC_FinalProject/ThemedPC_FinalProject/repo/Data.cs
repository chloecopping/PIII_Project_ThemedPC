using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThemedPC_FinalProject.Models;

namespace ThemedPC_FinalProject.repo
{
    internal class Data
    {
        private static string _pokemonFile = "./AppData/Pokemon.csv";
        public static List<Pokemon> SeedPokemon()
        {
            List<Pokemon> everyPokemon = new List<Pokemon>();
            if (File.Exists(_pokemonFile))
            {
                try
                {
                    string[] allPokemon = File.ReadAllLines(_pokemonFile);

                    foreach (string pokemon in allPokemon) 
                    {
                        everyPokemon.Add(new Pokemon { CSVData = pokemon });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}");
                }
            } 
            return everyPokemon;
        }
    }
}
