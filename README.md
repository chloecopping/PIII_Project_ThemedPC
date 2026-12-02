# ⚡ ThemedPC — Pokémon Battle Arena

## 📖 About the Project

ThemedPC is a turn-based Pokémon battle simulator for Windows, built in C# with WPF. You choose a Pokémon and battle a randomly selected computer opponent. Each turn you can **Fight** with one of four moves, **Rest** to heal, or **Run** to forfeit.

**Who it's for:**
- **Pokémon fans and casual players** get a quick, offline battle game with no setup. It keeps the core of a Pokémon battle (type advantages, attack power, and super effective vs. not very effective moves) but simplifies it so a match takes only a few minutes.
- **Programming students** get a readable example of object-oriented design. Classes model the Pokémon and their types, and inheritance separates single- and dual-type Pokémon. The data is stored in plain CSV files, so the project is easy to study and extend.

## 🎓 Purpose and Context

This was the final course project for **Programming III (420-3P6-AB), Fall 2025** at John Abbott College, built for **Topic 4: Battle Arena Game**.

The goal was to plan, design and build a complete desktop application using object-oriented programming, from planning documents and class diagrams through to a working, styled UI.

**Team ThemedPC**
- **Chloe Copping:** UI design, all windows and buttons, and some backend work
- **William Domingue-Fraser:** class design and battle logic, plus the Battle and Winner screens

## ✨ Other Details

- **17 Pokémon** with sprites, stats and Pokédex entries, plus **48 moves** split into physical and special attacks
- **All 18 types**, using a full type effectiveness chart (2×, 1×, 0.5× or 0× damage)
- **Add, edit or delete Pokémon:** double-click a Pokémon to change its stats, types or description
- **Win/loss tracking** that's saved between sessions
- **CSV data:** Pokémon, moves, the type chart and stats are all stored in `AppData/`
- **Sprites** come from [PokeAPI](https://github.com/PokeAPI/sprites), so an internet connection is needed for the images
- **Built with:** C#, .NET 9, WPF and Visual Studio
- **To run it:** open `ThemedPC_FinalProject/ThemedPC_FinalProject.sln` in Visual Studio 2022 or later and press **F5**

---

*A student project made for learning purposes. Pokémon and all related names are trademarks of Nintendo, Game Freak and The Pokémon Company. This project is not affiliated with or endorsed by them.*
