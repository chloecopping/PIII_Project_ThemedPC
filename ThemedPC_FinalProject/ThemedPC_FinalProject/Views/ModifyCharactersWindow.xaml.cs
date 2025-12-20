using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using ThemedPC_FinalProject.Models;
using System.IO;

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for ModifyCharactersWindow.xaml
    /// </summary>
    public partial class ModifyCharactersWindow : Window
    {
        private ObservableCollection<Pokemon> _pokemon = new ObservableCollection<Pokemon>();

        public ModifyCharactersWindow()
        {
            InitializeComponent();
            lbPokemon.ItemsSource = _pokemon;
        }

        private string _locationToSave;
        private int _saveCount;
        private void Btn_SaveClicked(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_locationToSave))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV File | *.csv";

                if (saveFileDialog.ShowDialog() == true)
                {
                    _locationToSave = saveFileDialog.FileName;
                }
            }

            if (!string.IsNullOrEmpty(_locationToSave))
            {
                WritePokeToFile();
                _saveCount = _pokemon.Count();
            }
        }

        private void WritePokeToFile()
        {
            try
            {
                StringBuilder allPoke = new StringBuilder();

                foreach (Pokemon pokemon in _pokemon)
                    allPoke.Append(pokemon.CSVData);

                File.WriteAllText(_locationToSave, allPoke.ToString());
            }
            catch (Exception) 
            {
                MessageBox.Show("Error saving data");
            }
        }

        private void Btn_CreateClicked(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {
                _pokemon.Add(GetPokemon());

                lbPokemon.ItemsSource = _pokemon;
                lbPokemon.Items.Refresh();

                BtnClear_Clicked(sender, e);
            }
        }

        private bool ValidateInput()
        {
            StringBuilder error = new StringBuilder();

            if (string.IsNullOrEmpty(txtPName.Text))
            {
                error.AppendLine("A pokemon needs a name 😡");
            }

            if (string.IsNullOrEmpty(primaryType.Text))
            {
                error.AppendLine("A pokemon needs a type 😁");
            }

            if (string.IsNullOrEmpty(secondaryType.Text))
            {
                error.AppendLine("A pokemon needs a type 😁");
            }

            if (string.IsNullOrEmpty(txtFrontImgUrl.Text))
            {
                error.AppendLine("Please give the pokemon a body 🤣");
            }

            if (string.IsNullOrEmpty(txtBackImgUrl.Text))
            {
                error.AppendLine("Please give the pokemon a body 🤣");
            }

            if (string.IsNullOrEmpty(txtDescription.Text))
            {
                error.AppendLine("Please explain the pokemon");
            }

            if (string.IsNullOrEmpty(txtHP.Text))){
                error.AppendLine("Give the pokemon a default HP");
            }

            if (string.IsNullOrEmpty(txtPhysAttack.Text)){
                error.AppendLine("Give the pokemon a default Physical Attack");
            }

            if (string.IsNullOrEmpty(txtSpecialAttack.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Attack");
            }

            if (string.IsNullOrEmpty(txtPhysDef.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Defense");
            }

            if (string.IsNullOrEmpty(txtPhysDef.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Defense");
            }

            if (string.IsNullOrEmpty(error.ToString()))
            {
                return true;
            }

            MessageBox.Show(error.ToString(), "Missing Elements !", MessageBoxButton.OK, MessageBoxImage.Error)
            return false;
            
        }

        private Pokemon GetPokemon()
        {

        }
    }
}
