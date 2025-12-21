using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    internal static class Stats
    {
        #region Data Fields & Constant
        private static int _wins;
        private static int _losses;
        #endregion
        #region Properties & Methods
        /// <summary>
        /// Property for number of wins
        /// </summary>
        public static int Wins
        {
            get
            {
                return _wins;
            }
            set
            {
                _wins = value;
            }
        }
        /// <summary>
        /// Property for number of losses
        /// </summary>
        public static int Losses
        {
            get
            {
                return _losses;
            }
            set
            {
                _losses = value;
            }
        }
        /// <summary>
        /// Gets or sets the win and loss statistics as a comma-separated values (CSV) string.
        /// </summary>
        public static string CSVData
        {
            get
            {
                return $"{Wins},{Losses}";
            }
            set
            {
                try
                {
                    string[] statsInfo = value.Split(",");
                    const int WIN = 0, LOSS = 1;
                    Wins = int.Parse(statsInfo[WIN]);
                    Losses = int.Parse(statsInfo[LOSS]);
                }
                catch (Exception e)
                {
                    throw new Exception($"Error: {e.Message}");
                }
            }
            // if the CSV file never changes from the one we created, it should never fail unless it corrupts/deleted
            #endregion

        }
    }
}
