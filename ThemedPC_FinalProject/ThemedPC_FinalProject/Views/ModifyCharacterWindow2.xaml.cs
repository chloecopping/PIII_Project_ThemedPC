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

//===========================================================================================
/// Author: Chloe Copping & William Domingue - Fraser
// Date: December 2025
// 
// Project: Final Project/  ModifyCharactersWindow2.xaml.cs
// Description:
//             Interaction logic for ModifyCharactersWindow2.xaml
//============================================================================================

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for ModifyCharacterWindow2.xaml
    /// </summary>
    public partial class ModifyCharacterWindow2 : Window
    {
        /// <summary>
        /// Resets Values in ModifyCharacterWindow
        /// </summary>
        /// <param name="pokemon"></param>
        public ModifyCharacterWindow2(Pokemon pokemon)
        {
            InitializeComponent();

            cmbPrimaryType.Items.Clear();
            cmbSecondaryType.Items.Clear();
            cmbPrimaryType.ItemsSource = Enum.GetValues(typeof(PokemonType));
            cmbSecondaryType.ItemsSource = Enum.GetValues(typeof(PokemonType));
            // sets data to pokemon
            this.DataContext = pokemon;
        }
        /// <summary>
        /// marks changes have been saved and returns to ModifyCharacterWindow
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CloseClicked(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Changes have been saved");
            this.Close();
        }
    }
}
