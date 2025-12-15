using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    internal class Pokemon
    {
        #region Data Fields & Constants
        private string _name;
        private string _hp;
        private string _physcialAttackStat;
        private string _speciallAttackStat;
        private string _physcialDefenseStat;
        private string _specialDefenseStat;
        // Create Array of Attacks (class)
        #endregion
        #region Properties & Methods
        public string Name
        { 
            get 
            { 
                return _name; 
            } 
            set 
            { 
                _name = value; 
            } 
        }
        #endregion
    }
}
