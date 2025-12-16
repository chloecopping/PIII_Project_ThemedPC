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
        private Pokemon GetRandomPokemon()
        {
            Random random = new Random();
            Pokemon NPC = _pokemon[random.Next(0, _pokemon.Count + 1)];
            return NPC;
        }
    }
}
