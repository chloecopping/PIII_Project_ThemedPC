# Battle Arena Game - Pokémon


## Explanation
The goal is to develop a turn based battle game starting with PvC (Player vs Computer).
The Player can select a Pokémon or add/modify/delete them.
Each Pokémon takes turns fighting until one loses all it's HP

## Functionality

### Characters/Pokémon

Each Pokémon can have 1-2 types. (Inheritance Single Type -> Dual Type)
There are a total of 18 types. 
Each type can either be super effective, not very effective, or not effective at all to each other.
Each pokémon has a sprite (pixel image), name, [pokédex](https://pokemondb.net/pokedex/all) entry (description of a characteristic either physical/mental)

To Do For Chloe

### Management Window
To Do For Chloe
### Battle System

Each Turn a player will Select either Attack/Run/Rest

Attack -> Opens a Menu of four moves the Pokémon can use

Run -> Forfeits the match

Rest -> Heals HP but Skips Attack

Attack Damage is based on Attack/S.Attack, [STAB](https://pokemondb.net/type), Type Advantage/Disadvantage

### Special Abilities

Typically Pokemon have special abilities specified for themselves; for simplicity each pokemon will get a from a randomized selection.
Abilities can boost/debuff one of 4 Stats (Total of 8 for each scenario,
(Defense, Attack, Special Defense, Special Attack).
HP Will have no debuffs/boosts, ** Speed will have no affect as it's turned base, not same time.
Abilities will be activated at the beginning of the round.

### Game Modes

### Data Persistence

### Resources

https://pokemondb.net/type

https://pokemondb.net/pokedex/all