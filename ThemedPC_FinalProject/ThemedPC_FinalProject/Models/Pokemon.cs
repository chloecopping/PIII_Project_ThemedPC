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
        private OneElementalType _pokemonType;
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
        public string ImageBack
        {
            get
            {
                return _imageBack;
            }
            set
            {
                _imageBack = value;
            }
        }
        public string Description
        {
            get
            {
                return _description;
            }
            set
            {
                _description = value;
            }
        }
        public void TakeDamage()
        {
            // Implement when Attack class is created
        }
        public string CSVData
        {
            get 
            {
                return $"{Name}, {HP}, {ImageFront}"; 
            }
            set
            {
                const int NAME = 0, TYPE1 = 1, TYPE2 = 2, IMAGEFRONT = 3, IMAGEBACK = 4, HP = 5, PATTACK = 6, PDEFENSE = 7, SATTACK = 8, SDEFENSE = 9, DESCRIPTION = 10;

                try
                {
                    string[] pokemonInfo = value.Split(",");
                    Name = pokemonInfo[NAME];
                    if (pokemonInfo[TYPE2] == "None")
                    {
                        PokemonType primaryType = new PokemonType();
                        primaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE1]);
                        _pokemonType = new OneElementalType(primaryType);
                    }
                    else
                    {
                        PokemonType primaryType = new PokemonType();
                        PokemonType secondaryType = new PokemonType();
                        primaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE1]);
                        secondaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE2]);
                        _pokemonType = new TwoElementalType(primaryType, secondaryType);
                    }
                    ImageFront = pokemonInfo[IMAGEFRONT];
                    ImageBack = pokemonInfo[IMAGEBACK];
                    this.HP = double.Parse(pokemonInfo[HP]);
                    PhysicalAttackStat = double.Parse(pokemonInfo[PATTACK]);
                    SpecialAttackStat = double.Parse(pokemonInfo[SATTACK]);
                    PhysicalDefenseStat = double.Parse(pokemonInfo[PDEFENSE]);
                    SpecialDefenseStat = double.Parse(pokemonInfo[SDEFENSE]);
                    Description = pokemonInfo[DESCRIPTION];

                }
                catch (Exception e)
                {
                    throw new ArgumentException($"CSV Visitor Data is invalid\n{e.Message}");
                }
            }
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
