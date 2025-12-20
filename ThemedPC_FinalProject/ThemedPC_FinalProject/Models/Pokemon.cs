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
        private PokemonType _secondaryType;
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
        public double TakeDamage(Attack attack, Pokemon opponent)
        {
            if (attack.StatType == "PhysicalAttack")
                return _pokemonType.STAB(attack.Type, opponent.PrimaryType, opponent.SecondaryType) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + opponent.PhysicalAttackStat) / 10;
            else
                return _pokemonType.STAB(attack.Type, opponent.PrimaryType, opponent.SecondaryType) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + opponent.PhysicalAttackStat) / 10;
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
                        ElementalType = new OneElementalType(primaryType);
                        _secondaryType = PokemonType.None;
                    }
                    else
                    {
                        PokemonType primaryType = new PokemonType();
                        PokemonType secondaryType = new PokemonType();
                        primaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE1]);
                        _secondaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE2]);
                        ElementalType = new TwoElementalType(primaryType, _secondaryType);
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

        public override string ToString()
        {
            return $"Name: {Name} Primary Type: {PrimaryType} Secondary Type: {SecondaryType} Front Image: {ImageFront} Back Image: {ImageBack} HP: {HP} Physical Attack: {PhysicalAttackStat} Special Attack: {SpecialAttackStat} Physical Defense: {PhysicalDefenseStat} Special Defense: {SpecialDefenseStat} Description: {Description}";
        }
        public PokemonType PrimaryType
        {
            get
            {
                return _pokemonType.PrimaryType;
            }

        }
        public PokemonType SecondaryType
        {
            get
            {
                if (_secondaryType is not PokemonType.None)
                    return _secondaryType;
                return PokemonType.None;
            }
            set
            {
                _secondaryType = value;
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
        public Pokemon Clone()
        {
            return (Pokemon)this.MemberwiseClone();
        }
        public OneElementalType ElementalType
        {
            get
            {
                return _pokemonType;
            }
            set
            {
                _pokemonType = value;
            }
        }
        #endregion

    }
}
