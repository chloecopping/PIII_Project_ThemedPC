using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using ThemedPC_FinalProject.Models;
using ThemedPC_FinalProject.repo;
using System.IO;

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for ModifyCharactersWindow.xaml
    /// </summary>
    public partial class ModifyCharactersWindow : Window
    {

        public ModifyCharactersWindow(ObservableCollection<Pokemon> _pokemon)
        {
            InitializeComponent();

            //lbPokemon.ItemsSource = "../AppData/Pokemon";
        }

        private string FilePath = "../AppData/Pokemon.csv";
        private int _saveCount;
        private void Btn_SaveClicked(object sender, RoutedEventArgs e)
        {
            ////if (string.IsNullOrEmpty(_locationToSave))
            ////{
            ////    SaveFileDialog saveFileDialog = new SaveFileDialog();
            ////    saveFileDialog.Filter = "CSV File | *.csv";

            ////    if (saveFileDialog.ShowDialog() == true)
            ////    {
            ////        _locationToSave = saveFileDialog.FileName;
            ////    }
            ////}

            ////if (!string.IsNullOrEmpty(_locationToSave))
            ////{
            //    WritePokeToFile();
            //    _saveCount = _pokemon.Count();
            ////}
            ///

            try
            {
                string data = lbPokemon.ItemStringFormat;

                File.WriteAllText(FilePath, data);

                MessageBox.Show("Pokemon saved 😁");
            }
            catch (Exception)
            {
                MessageBox.Show("Pokemon could not be save 😔");
            }
        }

        private void lbPokemon_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            //string info = string.Empty;

            //for (int index = 0; index < _pokemon.Count; index++)
            //{
            //    Pokemon player = _pokemon[index];

            //    return player.ToString();
            //}

            //return string.Empty;

        }

        //private void Btn_DeleteClicked(object sender, RoutedEventArgs e)
        //{
        //    File.WriteAllText(FilePath, string.Empty);
        //}

        private void Btn_CreateClicked(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {

                lbPokemon.Items.Add(MakePoke());
                lbPokemon.Items.Refresh();

            }
        }

        public string MakePoke()
        {

            //return $"Name: {txtPName} Primary Type: {primaryType} Secondary Type: {secondaryType} Front Image: {txtFrontImgUrl} Back Image: {txtBackImgUrl} HP: {txtHP} Physical Attack: {txtPhysAttack} Special Attack: {txtSpecialAttack} Physical Defense: {txtPhysDef} Special Defense: {txtSpecialDef} Description: {txtDescription}";
            Name = txtPName.Text;
            primaryType = t

        }

        //private void WritePokeToFile()
        //{
        //    try
        //    {
        //        if (ValidateInput())
        //        {
        //           StringBuilder allPoke = new StringBuilder();

        //           foreach (Pokemon pokemon in _pokemon)
        //               allPoke.Append(pokemon.CSVData);

        //           File.WriteAllText(_locationToSave, allPoke.ToString());
        //        }
        //    }
        //    catch (Exception) 
        //    {
        //        MessageBox.Show("Error saving data");
        //    }
        //}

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

            if (string.IsNullOrEmpty(txtHP.Text))
            {
                error.AppendLine("Give the pokemon a default HP");
            }

            if (string.IsNullOrEmpty(txtPhysAttack.Text))
            {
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

            MessageBox.Show(error.ToString(), "Missing Elements !", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;

        }
    }
}
