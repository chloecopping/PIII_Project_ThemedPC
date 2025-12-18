using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    public class Attack
    {
        #region DataFields
        private string _name;
        private PokemonType _type = PokemonType.Normal;
        private double _power;
        private string _statType;
        private static List<Attack> _allAttacks;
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
        public PokemonType Type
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
        public double Power
        {
            get
            {
                return _power;
            }
            set
            {
                _power = value;
            }
        }
        public string StatType
        {
            get
            {
                return _statType;
            }
            set
            {
                _statType = value;
            }
        }
        #endregion
    }
}
