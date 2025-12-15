using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    public enum PokemonType
    {
        Normal,
        Fire,
        Water,
        Electric,
        Grass,
        Ice,
        Fighting,
        Poison,
        Ground,
        Flying,
        Psychic,
        Bug,
        Rock,
        Ghost,
        Dragon,
        Dark,
        Steel,
        Fairy
    }
    internal class OneElementalType
    {
        #region Data Fields & Constants
        private PokemonType _type;
        private static double[,] _advantageChart;
        private string _charData = "./AppData/AdvantageChart.csv";

        private const int TYPE_COUNT = 18;
        #endregion
    }
}
