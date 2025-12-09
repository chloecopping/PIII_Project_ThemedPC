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

Each pokemon image in the character selection window will be a button and have predefined values (name, type, image url, etc). The user 
will be able to choose wich pokemon they would like to use to battle in that list.


### Management Window

In the the character selection window a double click on a character acts as modify, it will bring you to a pop up window
to manage characters and reinput values or delete the pokemon entirely. On character selection there is a add button where you will
be redirected to the previously mentioned pop up window where you can input new values for a pokemon. In that pop up window,
there is a save button where you can save your changes after each use to the data file.

### Battle System

Each Turn a player will Select either Attack/Run/Rest

Attack -> Opens a Menu of four moves the Pokémon can use

Run -> Forfeits the match

Rest -> Heals HP but Skips Attack

Attack Damage is based on Attack/S.Attack, [STAB](https://pokemondb.net/type), Type Advantage/Disadvantage (2D Array to find if 1x, 0.5x, 2x)

### Special Abilities

Typically Pokemon have special abilities specified for themselves; for simplicity each pokemon will get a from a randomized selection.
Abilities can boost/debuff one of 4 Stats (Total of 8 for each scenario,
(Defense, Attack, Special Defense, Special Attack).
HP Will have no debuffs/boosts, ** Speed will have no affect as it's turned base, not same time.
Abilities will be activated at the beginning of the round.

### Game Modes

Single Player -> Player battles an NPC until one loses


### Data Persistence

All Characters will be saved to a CSV file
They will have:

Name, Type, (Image),

Attack1 Name, Attack1 Type, Attack1 Power, Attack1 Stat Type,

Attack2 Name, Attack Type, Attack2 Power, Attack2 Stat Type,

Attack3 Name, Attack Type, Attack3 Power, Attack3 Stat Type,

Attack4 Name, Attack Type, Attack4 Power, Attack4 Stat Type,

Attack Stat, S.Attack Stat, Defense Stat, S.Defense Stat, HP

(To Make the Player not too overpowered, they can't have a TOTAL base stat higher than the Pokemon God: [Arceus](https://pokemondb.net/pokedex/arceus))

Wins/Loss stats will be saved and can be copied

### Resources

https://pokemondb.net/type

https://pokemondb.net/pokedex/all

https://pokemondb.net/pokedex/arceus