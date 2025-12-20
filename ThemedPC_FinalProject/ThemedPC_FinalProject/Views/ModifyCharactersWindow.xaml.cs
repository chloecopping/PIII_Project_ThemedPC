using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using ThemedPC_FinalProject.Models;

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

            foreach (Pokemon pokemon in _pokemon)
            {
                lbPokemon.Items.Add(pokemon);
            }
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


        //private void Btn_DeleteClicked(object sender, RoutedEventArgs e)
        //{
        //    File.WriteAllText(FilePath, string.Empty);
        //}

        private void Btn_CreateClicked(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {

                lbPokemon.Items.Add(MakePoke());

            }
        }

        public Pokemon MakePoke()
        {
            if (cmbSecondaryType.SelectedValue is "None")
            {
                return new Pokemon
                {
                    Name = txtName.Text,
                    ElementalType = new OneElementalType((PokemonType)Enum.Parse(typeof(PokemonType), cmbPrimaryType.SelectedValue.ToString())),
                    SecondaryType = PokemonType.None,
                    ImageFront = txtBackImgUrl.Text,
                    ImageBack = txtBackImgUrl.Text,
                    HP = int.Parse(txtHP.Text),
                    PhysicalAttackStat = double.Parse(txtPhysAttack.Text),
                    SpecialAttackStat = double.Parse(txtSpecialAttack.Text),
                    PhysicalDefenseStat = double.Parse(txtPhysDef.Text),
                    SpecialDefenseStat = double.Parse(txtSpecialDef.Text),

                };

            }
            else
            {
                return new Pokemon
                {
                    Name = txtName.Name,
                    ElementalType = new TwoElementalType((PokemonType)Enum.Parse(typeof(PokemonType), cmbPrimaryType.Text), (PokemonType)Enum.Parse(typeof(PokemonType), cmbSecondaryType.Text)),
                    ImageFront = txtBackImgUrl.Text,
                    ImageBack = txtBackImgUrl.Text,
                    HP = int.Parse(txtHP.Text),
                    PhysicalAttackStat = Double.Parse(txtPhysAttack.Text),
                    SpecialAttackStat = Double.Parse(txtSpecialAttack.Text),
                    PhysicalDefenseStat = Double.Parse(txtPhysDef.Text),
                    SpecialDefenseStat = Double.Parse(txtSpecialDef.Text),
                };
            }

            //            pokemon.CSVData =  $"{txtName.Text.ToString()},{cmbPrimaryType.SelectedValue.ToString()},{cmbPrimaryType.SelectedValue.ToString()},{txtFrontImgUrl.Text},{txtBackImgUrl.Text},{txtHP.Text},{txtPhysAttack.Text},{txtSpecialAttack.Text},{txtPhysDef.Text},{txtSpecialDef.Text},{txtDescription.Text}";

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

            if (string.IsNullOrEmpty(txtName.Text))
            {
                error.AppendLine("A pokemon needs a name 😡");
            }
            else if (string.IsNullOrEmpty(cmbPrimaryType.Text))
            {
                error.AppendLine("A pokemon needs a type 😁");
            }
            else if (string.IsNullOrEmpty(cmbSecondaryType.Text))
            {
                error.AppendLine("A pokemon needs a type 😁");
            }
            else if (string.IsNullOrEmpty(txtFrontImgUrl.Text))
            {
                error.AppendLine("Please give the pokemon a body 🤣");
            }
            else if (string.IsNullOrEmpty(txtBackImgUrl.Text))
            {
                error.AppendLine("Please give the pokemon a body 🤣");
            }
            else if (string.IsNullOrEmpty(txtDescription.Text))
            {
                error.AppendLine("Please explain the pokemon");
            }
            else if (string.IsNullOrEmpty(txtHP.Text))
            {
                error.AppendLine("Give the pokemon a default HP");
            }
            else if (string.IsNullOrEmpty(txtPhysAttack.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Attack");
            }
            else if (string.IsNullOrEmpty(txtSpecialAttack.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Attack");
            }
            else if (string.IsNullOrEmpty(txtPhysDef.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Defense");
            }
            else if (string.IsNullOrEmpty(txtSpecialDef.Text))
            {
                error.AppendLine("Give the pokemon a default Physical Defense");
            }
            else if (!int.TryParse(txtHP.Text, out int hp))
            {
                error.AppendLine("HP is in wrong format.");
            }
            else if (!int.TryParse(txtPhysAttack.Text, out int pa))
            {
                error.AppendLine("Physical Attack is in wrong format.");
            }
            else if (!int.TryParse(txtSpecialAttack.Text, out int sa))
            {
                error.AppendLine("Special Attack is in wrong format.");
            }
            else if (!int.TryParse(txtPhysDef.Text, out int pd))
            {
                error.AppendLine("Physical Defense is in wrong format.");
            }
            else if (!int.TryParse(txtSpecialDef.Text, out int sd))
            {
                error.AppendLine("Special Defense is in wrong format.");
            }
            else if (string.IsNullOrEmpty(error.ToString()))
            {
                return true;
            }

            MessageBox.Show(error.ToString(), "Missing Elements !", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;

        }

        private void lbPokemon_MouseDoubleClick(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Pokemon modifyCharacter = lbPokemon.SelectedItem as Pokemon;

            if(modifyCharacter != null)
            {
                ModifyCharacterWindow2 modifyWindow = new ModifyCharacterWindow2(modifyCharacter);
                modifyWindow.ShowDialog();
            }
        }

        private void lbPokemon_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Pokemon modifyCharacter = lbPokemon.SelectedItem as Pokemon;

            if (modifyCharacter != null)
            {
                ModifyCharacterWindow2 modifyWindow = new ModifyCharacterWindow2(modifyCharacter);
                modifyWindow.ShowDialog();
            }
        }
    }
}
