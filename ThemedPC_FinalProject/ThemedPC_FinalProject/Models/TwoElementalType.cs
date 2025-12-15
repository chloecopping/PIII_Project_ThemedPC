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
        }
        #endregion
    }
}
