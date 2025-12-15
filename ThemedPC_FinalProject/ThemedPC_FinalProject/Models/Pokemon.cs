namespace ThemedPC_FinalProject.Models
{
    internal class Pokemon
    {
        #region Data Fields & Constants
        private string _name;
        private double _hp;
        private double _physcialAttackStat;
        private double _speciallAttackStat;
        private double _physcialDefenseStat;
        private double _specialDefenseStat;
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
        public double HP
        {
            get
            {
                return _hp;
            }
            set
            {
                _hp = value;
            }
        }
        public double PhyscialAttackStat
        {
            get
            {
                return _physcialAttackStat;
            }
            set
            {
                _physcialAttackStat = value;
            }
        }
                        #endregion

    }
}
