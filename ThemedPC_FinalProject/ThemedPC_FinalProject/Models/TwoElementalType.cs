using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    internal class TwoElementalType : OneElementalType
    {
        #region Data Fields & Constants
        private PokemonType _Type;
        #endregion
        #region Properties & Methods
        public override PokemonType Type
        {
            get
            {
                return _Type;
            }
            set
            {
                _Type = value;
            }
        }
        public override double STAB(PokemonType attackType)
        {
            const double REGULAR_ATTACK = 1;
            const double BONUS_ATTACK = 1.5;

            if (attackType == this.Type || attackType == base.Type)
            {
                return BONUS_ATTACK; //returns 1.5
            }
            return REGULAR_ATTACK; //returns 1
        }
        public override double TypeAdvantage(PokemonType attackType)
        {
            return base.TypeAdvantage(attackType) * AdvantageChart[(int)attackType, (int)Type];
        }
        #endregion
        #region Constructor
        public TwoElementalType(PokemonType primaryType, PokemonType secondaryType) : base(primaryType)
        {
            Type = secondaryType;
        }
        #endregion
    }
}
