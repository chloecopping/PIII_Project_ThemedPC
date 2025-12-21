using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThemedPC_FinalProject.Models;

namespace ThemedPC_FinalProject.repo
{
    internal static class Data
    {
        private static string _pokemonFile = "./AppData/Pokemon.csv";
        private static string _attackFile = "./AppData/Attacks.csv";
        /// <summary>
        /// Fetches the pokemon from the CSV
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static List<Pokemon> SeedPokemon()
        {
            List<Pokemon> everyPokemon = new List<Pokemon>();
            if (File.Exists(_pokemonFile))
            {
                try
                {
                    // loops for every pokemon in a CSV File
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
        public static List<Attack> SeedAttacks()
        {
            // loops for every attack in a CSV File
            List<Attack> attacksList = new List<Attack>();
            if (File.Exists(_attackFile))
            {
                try
                {
                    string[] attacks = File.ReadAllLines(_attackFile);

                    foreach (string attack in attacks)
                    {
                        attacksList.Add(new Attack { CSVData = attack });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error: {ex.Message}");
                }
            }
            return attacksList;
        }
    }
}
