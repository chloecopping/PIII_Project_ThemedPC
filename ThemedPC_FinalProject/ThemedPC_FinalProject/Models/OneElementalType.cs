using System;
using System.Collections.Generic;
using System.IO;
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
        Fairy,
        None
    }
    public class OneElementalType
    {
        #region Data Fields & Constants
        private PokemonType _type;
        private static double[,] _advantageChart;
        private string _charData = "./AppData/AdvantageChart.csv";

        private const int TYPE_COUNT = 18;
        #endregion
        #region Properties & Methods
        /// <summary>
        /// Property for a Pokemon's Elemental Type
        /// </summary>
        public virtual PokemonType PrimaryType
        {
            get 
            {
                return _type; 
            }
            set 
            {
                _type = value; 
            }
        }
        /// <summary>
        /// Get Only AdvantageChart
        /// </summary>
        public static double[,] AdvantageChart
        {
            get
            {
                return _advantageChart;
            }
            private set
            {
                _advantageChart = value;
            }
        }
        /// <summary>
        /// Checks if the Pokemon has a same Attack Type Bonus
        /// </summary>
        /// <param name="attackType"></param>
        /// <returns>double</returns>
        public virtual double STAB(PokemonType attackType, PokemonType primarytype, PokemonType secondaryType)
        {
            //STAB stands for Same Type Attack Bonus
            const double REUGULAR_ATTACK = 1;
            const double BONUS_ATTACK = 1.5;

            if (attackType == primarytype) // if the attack's type matches the pokemon's type it receives a bonus attack
            {
                return BONUS_ATTACK; // returns 1.5
            }
            return REUGULAR_ATTACK; // returns 1
        }
        /// <summary>
        /// Checks if the opposing Pokemon is weak against an attack
        /// </summary>
        /// <param name="attackType"></param>
        /// <returns>double</returns>
        public virtual double 
            TypeAdvantage(PokemonType attackType)
        {
            return AdvantageChart[(int)attackType,(int)PrimaryType];
            // Example if the attack if Fire and the player is Grass, it returns 2 for 2x damage
        }
        /// <summary>
        /// Populates the AdvantageChart Array
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void PopulateAdvantageArray()
        {
            const int ROW = 0;
            const int COLUMN = 1;

            StreamReader reader = null;
            if (File.Exists(_charData))
            {
                try
                {
                    reader = new StreamReader(_charData);
                    for (int i = 0; i < AdvantageChart.GetLength(ROW); i++)
                    {
                        string page = reader.ReadLine();
                        string[] advantages = page.Split(',');
                        for (int j = 0; j < AdvantageChart.GetLength(COLUMN); j++)
                        {
                            AdvantageChart[i, j] = double.Parse(advantages[j]);
                        }
                    }
                }
                catch (Exception e)
                {
                    throw new Exception("Error");
                }
            }
        }
        #endregion
        #region Constructor
        /// <summary>
        /// Instance of OneElementalType
        /// </summary>
        /// <param name="type"></param>
        public OneElementalType(PokemonType type)
        {
            PrimaryType = type;
            AdvantageChart = new double[TYPE_COUNT, TYPE_COUNT];
            PopulateAdvantageArray();
        }
        #endregion
    }
}
