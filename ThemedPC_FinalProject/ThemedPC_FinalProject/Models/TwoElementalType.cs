using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ThemedPC_FinalProject.Models
{
    public class TwoElementalType : OneElementalType
    {
        #region Data Fields & Constants
        private PokemonType _Type;
        #endregion
        #region Properties & Methods
        /// <summary>
        /// Property for PrimaryType inherited from OneElementalType
        /// </summary>
        public override PokemonType PrimaryType { get => base.PrimaryType; set => base.PrimaryType = value; }
        public PokemonType SecondaryType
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
        /// <summary>
        /// Calculates a bonus attack if the type is the same as the pokemon's
        /// </summary>
        /// <param name="attackType"></param>
        /// <param name="primarytype"></param>
        /// <param name="secondaryType"></param>
        /// <returns></returns>
        public override double STAB(PokemonType attackType, PokemonType primarytype, PokemonType secondaryType)
        {
            const double REGULAR_ATTACK = 1;
            const double BONUS_ATTACK = 1.5;

            if (attackType == primarytype || attackType == secondaryType) // if one of the types matches the attack type, they get a bonus attack
            {
                return BONUS_ATTACK; //returns 1.5
            }
            return REGULAR_ATTACK; //returns 1
        }
        /// <summary>
        /// Calaculates a result of an attack if the opponent is weak/strong or immune to the incoming attack
        /// </summary>
        /// <param name="attackType"></param>
        /// <returns>double</returns>
        public override double TypeAdvantage(PokemonType attackType)
        {
            return base.TypeAdvantage(attackType) * AdvantageChart[(int)attackType, (int)SecondaryType];
        }
        #endregion
        #region Constructor
        /// <summary>
        /// Creates an instance of a TwoElementalTypw
        /// </summary>
        /// <param name="primaryType"></param>
        /// <param name="secondaryType"></param>
        public TwoElementalType(PokemonType primaryType, PokemonType secondaryType) : base(primaryType)
        {
            SecondaryType = secondaryType;
        }
        #endregion
    }
}
