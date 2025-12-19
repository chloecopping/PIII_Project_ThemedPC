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

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for ModifyCharactersWindow.xaml
    /// </summary>
    public partial class ModifyCharactersWindow : Window
    {
        public ModifyCharactersWindow()
        {
            InitializeComponent();
        }

        private string _saveLocation;
        private string _saveCount;
        private void Btn_SaveClicked(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty())
        }
    }
}
