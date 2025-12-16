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

        public Pokemon ComputerPlayer()
        {
            // williams random pokemon
        }
        private void Btn_ClickSnorlax(object sender, RoutedEventArgs e)
        {
            const int FIRST_POKEMON = 0;
            Pokemon player = _pokemon[FIRST_POKEMON];
        }



        private void Btn_LoadClicked(object sender, RoutedEventArgs e)
        {
            Battle battleWindow = new Battle();
            battleWindow.Show();

        }
    }
}
