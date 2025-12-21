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
    /// 

    public partial class ModifyCharactersWindow : Window
    {

        public ModifyCharactersWindow(ObservableCollection<Pokemon> _pokemon)
        {
            InitializeComponent();

            foreach (Pokemon pokemon in _pokemon)
            {
                lbPokemon.Items.Add(pokemon);
            }
            // adds pokemon to a list
        }


        private string FilePath = "./AppData/Pokemon.csv";
        private int _saveCount;
        /// <summary>
        /// Saves pokemon to CSV file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SaveClicked(object sender, RoutedEventArgs e)
        { 
            try
            {

                lbPokemon.Items.Refresh(); //refreshes page
                foreach (Pokemon poke in lbPokemon.Items)
                {
                    File.AppendAllText(FilePath, $"{poke.Name},{poke.PrimaryType},{poke.SecondaryType},{poke.ImageFront},{poke.ImageBack},{poke.HP},{poke.PhysicalAttackStat},{poke.SpecialAttackStat},{poke.PhysicalDefenseStat},{poke.SpecialAttackStat},{poke.Description}");
                }

                MessageBox.Show("Pokemon saved 😁");

                CharacterSelectionWindow characterSelectionWindow = new CharacterSelectionWindow();
                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Pokemon could not be save 😔");
            }
        }
        /// <summary>
        /// Creates a pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CreateClicked(object sender, RoutedEventArgs e)
        {
            if (ValidateInput())
            {

                lbPokemon.Items.Add(MakePoke());

            }
        }
        /// <summary>
        /// gets a pokemon from the attributes selected
        /// </summary>
        /// <returns>Pokemon</returns>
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

        }
        /// <summary>
        /// Validates the input of a pokemon
        /// </summary>
        /// <returns></returns>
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
        /// <summary>
        /// opens window to modify a character
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lbPokemon_MouseDoubleClick(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            Pokemon modifyCharacter = lbPokemon.SelectedItem as Pokemon;

            if(modifyCharacter != null)
            {
                ModifyCharacterWindow2 modifyWindow = new ModifyCharacterWindow2(modifyCharacter);
                modifyWindow.ShowDialog();
            }
        }
        /// <summary>
        /// changes selection of a pokemon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
