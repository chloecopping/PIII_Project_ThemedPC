namespace ThemedPC_FinalProject.Models
{
    public class Pokemon
    {
        #region Data Fields & Constants
        private string _name;
        private int _hp;
        private int _maxHP;
        private double _physicalAttackStat;
        private double _specialAttackStat;
        private double _physicalDefenseStat;
        private double _specialDefenseStat;
        private OneElementalType _pokemonType;
        private TwoElementalType _pokemonType2;
        private string _imageFront;
        private string _imageBack;
        private string _description;
        private Attack[] _moveset = new Attack[MAX_ATTACKS];

        const int MAX_ATTACKS = 4;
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
        public int HP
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
        public int MaxHP
        {
            get
            {
                return _maxHP;
            }
            set
            {
                _maxHP = value;
            }
        }
        public double DealDamage(Attack attack)
        {
            if (attack.StatType == "SpecialAttack")
                return (_pokemonType.STAB(attack.Type) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + SpecialAttackStat) / 2);
            else
                return (_pokemonType.STAB(attack.Type) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + PhysicalAttackStat) / 2);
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
                        _pokemonType2 = new TwoElementalType(primaryType, secondaryType);
                    }
                    ImageFront = pokemonInfo[IMAGEFRONT];
                    ImageBack = pokemonInfo[IMAGEBACK];
                    this.HP = int.Parse(pokemonInfo[HP]);
                    MaxHP = int.Parse(pokemonInfo[HP]);
                    PhysicalAttackStat = double.Parse(pokemonInfo[PATTACK]);
                    SpecialAttackStat = double.Parse(pokemonInfo[SATTACK]);
                    PhysicalDefenseStat = double.Parse(pokemonInfo[PDEFENSE]);
                    SpecialDefenseStat = double.Parse(pokemonInfo[SDEFENSE]);
                    Description = pokemonInfo[DESCRIPTION];

                }
                catch (Exception e)
                {
                    throw new ArgumentException($"CSV Pokemon Data is invalid\n{e.Message}");
                }
            }
        }
        public PokemonType PrimaryType
        {
            get
            {
                if (_pokemonType is not null)
                    return _pokemonType.PrimaryType;
                else
                    return _pokemonType2.PrimaryType;
            }
        }
        public PokemonType SecondaryType
        {
            get
            {
                if (_pokemonType2 is not null)
                    return _pokemonType2.SecondaryType;
                else
                    return PokemonType.None;
            }
        }
        public Attack[] MoveSet
        {
            get
            {
                return _moveset;
            }
            set
            {
                _moveset = value;
            }
        }
        #endregion

    }
}
