using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ThemedPC_FinalProject.Models;
using ThemedPC_FinalProject.Views;
using ThemedPC_FinalProject.repo;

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
            foreach (Pokemon pokemon in Data.SeedPokemon())
            {
                _pokemon.Add(pokemon);
            }
        }
        private ObservableCollection<Pokemon> _pokemon = new ObservableCollection<Pokemon>();

        private void Btn_ClickSnorlax(object sender, RoutedEventArgs e)
        {
            const int FIRST_POKEMON = 0;
            Pokemon player = _pokemon[FIRST_POKEMON];
            Pokemon NPC = GetRandomPokemon();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
        }

        private void Btn_LoadClicked(object sender, RoutedEventArgs e)
        {

        }

        private void Btn_Charmander(object sender, RoutedEventArgs e)
        {
            const int Index = 1;
            Pokemon player = _pokemon[Index];
            Pokemon NPC = GetRandomPokemon();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
        }

        private void Btn_Bulbasaur(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            Pokemon player = _pokemon[Index];
            Pokemon NPC = GetRandomPokemon();
            Battle battleWindow = new Battle(player, NPC);
            battleWindow.Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            const int Index = 3;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            const int Index = 4;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            const int Index = 5;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            const int Index = 6;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            const int Index = 7;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            const int Index = 8;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            const int Index = 9;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            const int Index = 10;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_10(object sender, RoutedEventArgs e)
        {
            const int Index = 11;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            const int Index = 12;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {
            const int Index = 13;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {
            const int Index = 14;
            Pokemon player = _pokemon[Index];
        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {
            const int Index = 15;
            Pokemon player = _pokemon[Index];
        }
        private Pokemon GetRandomPokemon()
        {
            Random random = new Random();
            Pokemon NPC = _pokemon[random.Next(0, _pokemon.Count)];
            return NPC;
        }

        private void Btn_AddClicked(object sender, RoutedEventArgs e)
        {
            ModifyCharactersWindow modifyCharactersWindow = new ModifyCharactersWindow();
            modifyCharactersWindow.Show();
        }
    }
}
