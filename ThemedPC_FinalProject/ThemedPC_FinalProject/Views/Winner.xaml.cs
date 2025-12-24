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
using ThemedPC_FinalProject.Models;
using System.IO;


//===========================================================================================
/// Author: Chloe Copping & William Domingue - Fraser
// Date: December 2025
// 
// Project: Final Project/  Winner.xaml.cs
// Description:
//             Interaction logic for Winner.xaml
//============================================================================================

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for Winner.xaml
    /// </summary>
    public partial class Winner : Window
    {
        private string _saveLocation = "./AppData/Stats.csv";
        /// <summary>
        /// Instance of Winner window
        /// </summary>
        /// <param name="winningPokemon"></param>
        public Winner(Pokemon winningPokemon)
        {
            InitializeComponent();
            txtWins.Text = $"Wins: {Stats.Wins}";
            txtLosses.Text = $"Losses: {Stats.Losses}";
            WinningPokemon.DataContext = winningPokemon;
            WriteToStatFile();
        }

        private void Btn_PlayAgainClicked(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        private void WriteToStatFile()
        {
            try
            {
                    File.WriteAllText(_saveLocation, Stats.CSVData);
            }
            catch (Exception)
            {
                MessageBox.Show("error saving the data");
            }
        }
    }
}
