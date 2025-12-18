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
        public string CSVData
        {
            set
            {

                try
                {
                    string[] attackInfo = value.Split(",");
                    const int NAME = 0, TYPE = 1, POWER = 2, STATTYPE = 3;

                    Name = attackInfo[NAME];
                    Type = (PokemonType)Enum.Parse(typeof(PokemonType), attackInfo[TYPE]);
                    Power = double.Parse(attackInfo[POWER]);
                    StatType = attackInfo[STATTYPE];

                }
                catch (Exception e)
                {
                    throw new ArgumentException($"CSV Attacks Data is invalid\n{e.Message}");
                }
            }
        }
        #endregion
    }
}
