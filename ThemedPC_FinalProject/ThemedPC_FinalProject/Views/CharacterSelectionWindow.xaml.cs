using System.Collections.ObjectModel;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ThemedPC_FinalProject.Models;
using ThemedPC_FinalProject.repo;
using ThemedPC_FinalProject.Views;

namespace ThemedPC_FinalProject
{
    /// <summary>
    /// Interaction logic for CharacterSelectionWindow.xaml
    /// </summary>
    public partial class CharacterSelectionWindow : Window
    {
        public CharacterSelectionWindow()
        {
            int checkIndex = 0;
            InitializeComponent();
            foreach (Attack attack in Data.SeedAttacks())
            {
                _attack.Add(attack);
            }
            foreach (Pokemon pokemon in Data.SeedPokemon())
            {
                _pokemon.Add(pokemon);
            }

            lbPlayPoke.ItemsSource = "./AppData/Pokemon.csv";

        }
        private ObservableCollection<Pokemon> _pokemon = new ObservableCollection<Pokemon>();
        private ObservableCollection<Attack> _attack = new ObservableCollection<Attack>();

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
        private Pokemon GetPlayerPokemon(int attack1, int attack2, int attack3, int attack4, int pokemonNumber)
        {
            Pokemon player = _pokemon[pokemonNumber].Clone();
            player.MoveSet[attack1] = GetRandomAttack();
            player.MoveSet[attack2] = GetRandomAttack();
            player.MoveSet[attack3] = GetRandomAttack();
            player.MoveSet[attack4] = GetRandomAttack();
            return player;
        }
        private Pokemon GetRandomPokemonAll(int attack1, int attack2, int attack3, int attack4)
        {
            Pokemon NPC = GetRandomPokemon();
            NPC.MoveSet[attack1] = GetRandomAttack();
            NPC.MoveSet[attack2] = GetRandomAttack();
            NPC.MoveSet[attack3] = GetRandomAttack();
            NPC.MoveSet[attack4] = GetRandomAttack();

            return NPC;
        }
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
        private Pokemon GetRandomPokemon()
        {
            Random random = new Random();
            Pokemon NPC = _pokemon[random.Next(0, _pokemon.Count)].Clone();
            return NPC;
        }
        private void Btn_AddClicked(object sender, RoutedEventArgs e)
        {
            ModifyCharactersWindow modifyCharactersWindow = new ModifyCharactersWindow(_pokemon);
            modifyCharactersWindow.Show();
        }

        public Attack GetRandomAttack()
        {
            Random random = new Random();
            Attack attack = _attack[random.Next(0, _attack.Count)];
            return attack;

        }

    }
}
