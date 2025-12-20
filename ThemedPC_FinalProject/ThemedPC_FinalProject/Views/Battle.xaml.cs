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
using ThemedPC_FinalProject.Models;
using System.Security.Cryptography.Pkcs;

namespace ThemedPC_FinalProject.Views
{
    /// <summary>
    /// Interaction logic for Battle.xaml
    /// </summary>
    public partial class Battle : Window
    {
        private Pokemon player = null;
        private Pokemon npc = null;
        public Battle(Pokemon p1, Pokemon p2)
        {
            InitializeComponent();
            player = p1;
            npc = p2;
            NPCSection.DataContext = npc;
            PlayerSection.DataContext = player;
            if (player.SecondaryType is not PokemonType.None)
            {
                SecondaryType.Text = player.SecondaryType.ToString();
            }
        }

        private void btn_RunClicked(object sender, RoutedEventArgs e)
        {
            Winner winnerWindow = new Winner();
            winnerWindow.Show();
            this.Close();
        }

        private void Btn_FightClicked(object sender, RoutedEventArgs e)
        {
            AttackButton.Visibility = Visibility.Collapsed;
            RestButton.Visibility = Visibility.Collapsed;
            RunButton.Visibility = Visibility.Collapsed;
            Return.Visibility = Visibility.Visible;
            Attack1.Visibility = Visibility.Visible;
            Attack2.Visibility = Visibility.Visible;
            Attack3.Visibility = Visibility.Visible;
            Attack4.Visibility = Visibility.Visible;
        }

        private void Btn_ReturnClick(object sender, RoutedEventArgs e)
        {
            AttackButton.Visibility = Visibility.Visible;
            RestButton.Visibility = Visibility.Visible;
            RunButton.Visibility = Visibility.Visible;
            Return.Visibility = Visibility.Collapsed;
            Attack1.Visibility = Visibility.Collapsed;
            Attack2.Visibility = Visibility.Collapsed;
            Attack3.Visibility = Visibility.Collapsed;
            Attack4.Visibility = Visibility.Collapsed;
        }
        private int AdjustAttack(Pokemon defender, Pokemon offender, int attack)
        {
            defender.HP -= (int)offender.TakeDamage();
            return defender.HP;
        }
        private void Attack1_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK1 = 0;
            NPCHealthBar.DataContext = AdjustAttack(npc,player,ATTACK1);
        }

        private void Attack2_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK2 = 1;
        }

        private void Attack3_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK3 = 2;
        }

        private void Attack4_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK3 = 2;
        }
    }
}
