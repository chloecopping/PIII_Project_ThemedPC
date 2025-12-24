using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ThemedPC_FinalProject.Models;
using ThemedPC_FinalProject.repo;


//===========================================================================================
/// Author: Chloe Copping & William Domingue - Fraser
// Date: December 2025
// 
// Project: Final Project/ MainWindow.xaml.cs
// Description:
//             Interaction logic for MainWindow.xaml
//============================================================================================

namespace ThemedPC_FinalProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Instance of MainWindow
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }
        /// <summary>
        /// opens character window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_PlayClicked(object sender, RoutedEventArgs e)
        {
            CharacterSelectionWindow characterSelectionWindow = new CharacterSelectionWindow();
            characterSelectionWindow.Show();
            this.Close();
        }
    }
}