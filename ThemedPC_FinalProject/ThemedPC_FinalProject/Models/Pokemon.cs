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
        /// <summary>
        /// Propert for a Name of a Pokemon
        /// </summary>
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
        /// <summary>
        /// Property for HP of a pokemon
        /// </summary>
        public int HP
        {
            get
            {
                return _hp;
            }
            set
            {
                if (value >= 0)
                    _hp = value;
            }
        }
        /// <summary>
        /// Physical Attack Stat of a pokemon
        /// </summary>
        public double PhysicalAttackStat
        {
            get
            {
                return _physicalAttackStat;
            }
            set
            {
                if (value >= 0)
                    _physicalAttackStat = value;
            }
        }
        /// <summary>
        /// Special Attack Stat of a pokemon
        /// </summary>
        public double SpecialAttackStat
        {
            get
            {
                return _specialAttackStat;
            }
            set
            {
                if (value >= 0)
                _specialAttackStat = value;
            }
        }
        /// <summary>
        /// Physical Defense Stat of a pokemon
        /// </summary>
        public double PhysicalDefenseStat
        {
            get
            {
                return _physicalDefenseStat;
            }
            set
            {
                if (value >= 0)
                    _physicalDefenseStat = value;
            }

        }
        /// <summary>
        /// Special Defense Stat of a pokemon
        /// </summary>
        public double SpecialDefenseStat
        {
            get
            {
                return _specialDefenseStat;
            }
            set
            {
                if (value >= 0)
                    _specialDefenseStat = value;
            }
        }
        /// <summary>
        /// Front of an Image for a pokemon
        /// </summary>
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
        /// <summary>
        /// back of an image for a pokemon
        /// </summary>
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
        /// <summary>
        /// Pokedex Description of an image
        /// </summary>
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
                if (value >= 0)
                    _maxHP = value;
            }
        }
        public double TakeDamage(Attack attack, Pokemon opponent)
        {
            const int ADJUST_ATTACK = 10;
            double attackTotal;
            if (attack.StatType == "PhysicalAttack")
                attackTotal = _pokemonType.STAB(attack.Type, opponent.PrimaryType, opponent.SecondaryType) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + opponent.PhysicalAttackStat) / ADJUST_ATTACK;
            else
                attackTotal = _pokemonType.STAB(attack.Type, opponent.PrimaryType, opponent.SecondaryType) * _pokemonType.TypeAdvantage(attack.Type) * (attack.Power + opponent.SpecialAttackStat) / ADJUST_ATTACK;

            if (attackTotal < 0)
                attackTotal = 0;
            return attackTotal;

            // returns the total damage done to a pokemon using its STAB, advantage, the attack's power and the pokemon's attack Stat
            // if an attack results in an negative
        }
        /// <summary>
        /// Gets or sets the Pokémon data as a comma-separated values (CSV) string.
        /// </summary>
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
                    if (pokemonInfo[TYPE2] == "None") // Checks if a pokemon has two types or one
                    {
                        PokemonType primaryType = new PokemonType();
                        primaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE1]);
                        ElementalType = new OneElementalType(primaryType); // sets pokemon to one Type (that way it uses STAB/TypeAdvantage accordingly)
                        SecondaryType = PokemonType.None;
                    }
                    else
                    {
                        PokemonType primaryType = new PokemonType();
                        PokemonType secondaryType = new PokemonType();
                        primaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE1]);
                        SecondaryType = (PokemonType)Enum.Parse(typeof(PokemonType), pokemonInfo[TYPE2]);
                        ElementalType = new TwoElementalType(primaryType, _secondaryType); // sets pokemon to one Type (that way it uses STAB/TypeAdvantage accordingly)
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
        /// <summary>
        /// Returns a Pokemon but just as a string
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Name: {Name} Primary Type: {PrimaryType} Secondary Type: {SecondaryType} Front Image: {ImageFront} Back Image: {ImageBack} HP: {HP} Physical Attack: {PhysicalAttackStat} Special Attack: {SpecialAttackStat} Physical Defense: {PhysicalDefenseStat} Special Defense: {SpecialDefenseStat} Description: {Description}";
        }
        /// <summary>
        /// Property for primarytype of a pokemon
        /// </summary>
        public PokemonType PrimaryType
        {
            get
            {
                return _pokemonType.PrimaryType;
            }

        }
        /// <summary>
        /// Property of a secondary type of a pokemon
        /// </summary>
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
        /// <summary>
        /// List of 4 attacks of a pokemon
        /// </summary>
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
        /// <summary>
        /// Clones a pokemon object
        /// </summary>
        /// <returns></returns>
        public Pokemon Clone()
        {
            return (Pokemon)this.MemberwiseClone();
        }
        /// <summary>
        /// Property for the type of class the pokemon is
        /// </summary>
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
