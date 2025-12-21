using System.Collections.ObjectModel;
using System.Windows;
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
            const int FIRST_POKEMON = 0;
            const int ATTACK_ONE = 0;
            const int ATTACK_TWO = 1;
            const int ATTACK_THREE = 2;
            const int ATTACK_FOUR = 3;
            Pokemon player = _pokemon[FIRST_POKEMON].Clone();
            Pokemon NPC = GetRandomPokemon();
            player.MoveSet[ATTACK_ONE] = GetRandomAttack();
            player.MoveSet[ATTACK_TWO] = GetRandomAttack();
            player.MoveSet[ATTACK_THREE] = GetRandomAttack();
            player.MoveSet[ATTACK_FOUR] = GetRandomAttack();
            NPC.MoveSet[ATTACK_ONE] = GetRandomAttack();
            NPC.MoveSet[ATTACK_TWO] = GetRandomAttack();
            NPC.MoveSet[ATTACK_THREE] = GetRandomAttack();
            NPC.MoveSet[ATTACK_FOUR] = GetRandomAttack();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            player = null;
            NPC = null;
            this.Close();
        }

        private void Btn_ClickPokemon2(object sender, RoutedEventArgs e)
        {
            const int Index = 1;
            Pokemon player = _pokemon[Index];
            Pokemon NPC = GetRandomPokemon();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            this.Close();
        }

        private void Btn_ClickPokemon3(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            Pokemon player = _pokemon[Index];
            Pokemon NPC = GetRandomPokemon();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
            this.Close();
        }

        private void Btn_ClickPokemon4(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon5(object sender, RoutedEventArgs e)
        {
            const int Index = 4;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon6(object sender, RoutedEventArgs e)
        {
            const int Index = 5;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon7(object sender, RoutedEventArgs e)
        {
            const int Index = 6;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon8(object sender, RoutedEventArgs e)
        {
            const int Index = 7;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon9(object sender, RoutedEventArgs e)
        {
            const int Index = 8;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon10(object sender, RoutedEventArgs e)
        {
            const int Index = 9;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon11(object sender, RoutedEventArgs e)
        {
            const int Index = 10;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon12(object sender, RoutedEventArgs e)
        {
            const int Index = 11;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon13(object sender, RoutedEventArgs e)
        {
            const int Index = 12;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon14(object sender, RoutedEventArgs e)
        {
            const int Index = 13;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon15(object sender, RoutedEventArgs e)
        {
            const int Index = 14;
            Pokemon player = _pokemon[Index];
        }

        private void Btn_ClickPokemon16(object sender, RoutedEventArgs e)
        {
            const int Index = 15;
            Pokemon player = _pokemon[Index];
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
