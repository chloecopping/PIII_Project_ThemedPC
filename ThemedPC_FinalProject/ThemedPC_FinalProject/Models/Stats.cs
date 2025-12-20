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
            #endregion

        }
    }
}
