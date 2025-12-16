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
            if (File.Exists(_pokemonFile))
            {
                try
                {
                    string[] allpokemon = File.ReadAllLines(_pokemonFile);

                    foreach (string pokemon in allpokemon) 
                    {

                    }
                }
                catch (Exception ex)
                {

                }
            }    
        }
    }
}
