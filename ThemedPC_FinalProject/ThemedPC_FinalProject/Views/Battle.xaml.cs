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

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for Battle.xaml
    /// </summary>
    public partial class Battle : Window
    {
        public Battle()
        {
            InitializeComponent();
        }

        private void GetData()
        {
            // TODO  IMPLEMENT SeedPokemon
            // return string for image, but make 
            // more methods to return attack damage and etc
        }

        private void btn_RunClicked(object sender, RoutedEventArgs e)
        {
            Winner winnerWindow = new Winner();
            winnerWindow.Show();
        }
    }
}
