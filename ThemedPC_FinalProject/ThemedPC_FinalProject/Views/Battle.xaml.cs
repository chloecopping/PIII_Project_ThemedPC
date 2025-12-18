using System;
using System.Collections.Generic;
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
using ThemedPC_FinalProject.Views;
using ThemedPC_FinalProject.repo;
using ThemedPC_FinalProject.Models;

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for Battle.xaml
    /// </summary>
    public partial class Battle : Window
    {
        public Battle(Pokemon p1, Pokemon p2)
        {
            InitializeComponent();
            NPCSelection.DataContext = p2;
            PlayerSection.DataContext = p1;
        }

        //private void GetData()
        //{
        //    // TODO  IMPLEMENT SeedPokemon
        //    // return string for image, but make 
        //    // more methods to return attack damage and etc
        //    List<Pokemon> pokemons = new List<Pokemon>();

        //    pokemons = repo.Data.SeedPokemon();
        //}

        private void btn_RunClicked(object sender, RoutedEventArgs e)
        {
            Winner winnerWindow = new Winner();
            winnerWindow.Show();
            this.Close();
        }

        private void Btn_Attack(object sender, RoutedEventArgs e)
        {
            AttackButton.Visibility = Visibility.Collapsed;
            RestButton.Visibility = Visibility.Collapsed;
            RunButton.Visibility = Visibility.Collapsed;
            Return.Visibility = Visibility.Visible;
        }

        private void Btn_ReturnClick(object sender, RoutedEventArgs e)
        {
            AttackButton.Visibility = Visibility.Visible;
            RestButton.Visibility = Visibility.Visible;
            RunButton.Visibility = Visibility.Visible;
            Return.Visibility = Visibility.Collapsed;
        }
    }
}
