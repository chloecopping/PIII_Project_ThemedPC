namespace ThemedPC_FinalProject.Models
{
    internal class Pokemon
    {
        #region Data Fields & Constants
        private string _name;
        private double _hp;
        private double _physicalAttackStat;
        private double _specialAttackStat;
        private double _physicalDefenseStat;
        private double _specialDefenseStat;
        private TwoElementalType _pokemonType;
        private string _imageFront;
        private string _imageBack;
        private string _description;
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
        public double PhysicalAttackStat
        {
            get
            {
                return _physicalAttackStat;
            }
            set
            {
                _physicalAttackStat = value;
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
        public double PhysicalDefenseStat
        {
            get
            {
                return _physicalDefenseStat;
            }
            set
            {
                _physicalDefenseStat = value;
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
        public string ImageFront
        {
            get
            {
                return _imageFront;
            }
            set
            {
                _imageFront = value;
            }
        }
        public void TakeDamage()
        {
            // Implement when Attack class is created
        }
        public string CSVData
        {
            get { return $"{Name}, {HP}, {}"}
        }
        #endregion
        #region Constructor
        public Pokemon(TwoElementalType type, string name, double pAttack, double sAttack, double pDefense, double sDefense)
        {
            _pokemonType = type;
            Name = name;
            PhysicalAttackStat = pAttack;
            SpecialAttackStat = sAttack;
            PhysicalDefenseStat = pDefense;
            SpecialDefenseStat = sDefense;

        }
        #endregion

    }
}
