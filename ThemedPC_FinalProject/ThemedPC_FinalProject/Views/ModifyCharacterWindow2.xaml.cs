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

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for ModifyCharacterWindow2.xaml
    /// </summary>
    public partial class ModifyCharacterWindow2 : Window
    {
        public ModifyCharacterWindow2(Pokemon pokemon)
        {
            InitializeComponent();

            cmbPrimaryType.ItemsSource = Enum.GetValues(typeof(PokemonType));
            cmbSecondaryType.ItemsSource = Enum.GetValues(typeof(PokemonType));

            this.DataContext = pokemon;
        }
    }
}
