using System.Collections.ObjectModel;
using System.Windows;
using ThemedPC_FinalProject.Models;
using ThemedPC_FinalProject.repo;
using ThemedPC_FinalProject.Views;

//===========================================================================================
/// Author: Chloe Copping & William Domingue - Fraser
// Date: December 2025
// 
// Project: Final Project/ CharacterSelectionWindow.xaml.cs
// Description:
//             Interaction logic for CharacterSelectionWindow.xaml
//============================================================================================
namespace ThemedPC_FinalProject
{
    /// <summary>
    /// Interaction logic for CharacterSelectionWindow.xaml
    /// </summary>
    public partial class CharacterSelectionWindow : Window
    {
        /// <summary>
        /// instance  of a character selection window
        /// </summary>
        public CharacterSelectionWindow()
        {
            InitializeComponent();
            foreach (Attack attack in Data.SeedAttacks())
            {
                _attack.Add(attack);
            }
            foreach (Pokemon pokemon in Data.SeedPokemon())
            {
                _pokemon.Add(pokemon);
            }
            // adds pokemon and attacks to a data field
            lbPlayPoke.ItemsSource = "./AppData/Pokemon.csv";

        }
        private ObservableCollection<Pokemon> _pokemon = new ObservableCollection<Pokemon>();
        private ObservableCollection<Attack> _attack = new ObservableCollection<Attack>();
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon1(object sender, RoutedEventArgs e)
        {
            const int Index = 0;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE,ATTACK_TWO,ATTACK_THREE,ATTACK_FOUR,Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE,ATTACK_TWO,ATTACK_THREE,ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// gets a pokemon and attacks for player
        /// </summary>
        /// <param name="attack1"></param>
        /// <param name="attack2"></param>
        /// <param name="attack3"></param>
        /// <param name="attack4"></param>
        /// <param name="pokemonNumber"></param>
        /// <returns></returns>
        private Pokemon GetPlayerPokemon(int attack1, int attack2, int attack3, int attack4, int pokemonNumber)
        {
            Pokemon player = _pokemon[pokemonNumber].Clone();
            player.MoveSet[attack1] = GetRandomAttack();
            player.MoveSet[attack2] = GetRandomAttack();
            player.MoveSet[attack3] = GetRandomAttack();
            player.MoveSet[attack4] = GetRandomAttack();
            return player;
        }
        /// <summary>
        /// gets random for npc Attacks/Pokemon
        /// </summary>
        /// <param name="attack1"></param>
        /// <param name="attack2"></param>
        /// <param name="attack3"></param>
        /// <param name="attack4"></param>
        /// <returns></returns>
        private Pokemon GetRandomPokemonAll(int attack1, int attack2, int attack3, int attack4)
        {
            Pokemon NPC = GetRandomPokemon();
            NPC.MoveSet[attack1] = GetRandomAttack();
            NPC.MoveSet[attack2] = GetRandomAttack();
            NPC.MoveSet[attack3] = GetRandomAttack();
            NPC.MoveSet[attack4] = GetRandomAttack();

            return NPC;
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon2(object sender, RoutedEventArgs e)
        {
            const int Index = 1;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon3(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon4(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon5(object sender, RoutedEventArgs e)
        {
            const int Index = 4;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon6(object sender, RoutedEventArgs e)
        {
            const int Index = 5;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon7(object sender, RoutedEventArgs e)
        {
            const int Index = 6;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon8(object sender, RoutedEventArgs e)
        {
            const int Index = 7;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon9(object sender, RoutedEventArgs e)
        {
            const int Index = 8;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon10(object sender, RoutedEventArgs e)
        {
            const int Index = 9;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon11(object sender, RoutedEventArgs e)
        {
            const int Index = 10;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon12(object sender, RoutedEventArgs e)
        {
            const int Index = 11;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon13(object sender, RoutedEventArgs e)
        {
            const int Index = 12;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon14(object sender, RoutedEventArgs e)
        {
            const int Index = 13;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon15(object sender, RoutedEventArgs e)
        {
            const int Index = 14;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        /// <summary>
        /// initiates battle with chosen pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_ClickPokemon16(object sender, RoutedEventArgs e)
        {
            const int Index = 15;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = GetPlayerPokemon(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR, Index);
            Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }
        // retrieves a random pokemon
        private Pokemon GetRandomPokemon()
        {
            Random random = new Random();
            Pokemon NPC = _pokemon[random.Next(0, _pokemon.Count)].Clone();
            return NPC;
        }
        /// <summary>
        /// opens menu to modify pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CreatePokemonClicked(object sender, RoutedEventArgs e)
        {
            ModifyCharactersWindow modifyCharactersWindow = new ModifyCharactersWindow(_pokemon);
            modifyCharactersWindow.Show();
            this.Close();
        }
        /// <summary>
        /// Retrieves random attack
        /// </summary>
        /// <returns></returns>
        public Attack GetRandomAttack()
        {
            Random random = new Random();
            Attack attack = _attack[random.Next(0, _attack.Count)];
            return attack;

        }

        /// <summary>
        /// Allows user to play with custom pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lbPlayPokemon_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Pokemon player = lbPlayPoke.SelectedItem as Pokemon;

            if (player != null)
            {
                const int ATTACK_ONE = 0;
                const int ATTACK_TWO = 1;
                const int ATTACK_THREE = 2;
                const int ATTACK_FOUR = 3;
                Pokemon NPC = GetRandomPokemonAll(ATTACK_ONE, ATTACK_TWO, ATTACK_THREE, ATTACK_FOUR);
                Battle battleWindow = new Battle(player, NPC);
                battleWindow.Show();
                player = null;
                NPC = null;
                this.Close();
            }
            else
            {
                MessageBox.Show("Cannot play with nothing");
            }
        }
    }
}
