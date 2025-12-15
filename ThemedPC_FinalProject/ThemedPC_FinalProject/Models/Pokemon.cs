namespace ThemedPC_FinalProject.Models
{
    internal class Pokemon
    {
        #region Data Fields & Constants
        private string _name;
        private double _hp;
        private double _physcialAttackStat;
        private double _specialAttackStat;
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
        public double SpecialAttackStat
        {
            get
            {
                return _specialAttackStat;
            }
            set
            {
                _specialAttackStat = value;
            }
        }
        public double PhyscialDefenseStat
        {
            get
            {
                return _physcialDefenseStat;
            }
            set
            {
                _physcialDefenseStat = value;
            }

        }
        public double SpecialDefenseStat
        {
            get
            {
                return _specialDefenseStat;
            }
            set
            {
                _specialDefenseStat = value;
            }
        }
        public void TakeDamage()
        {
            // Implement when Attack class is created
        }
        #endregion

    }
}
