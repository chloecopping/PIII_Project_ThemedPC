using System.Windows;
using ThemedPC_FinalProject.Models;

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
            AttackSection.DataContext = player;
            if (player.SecondaryType is not PokemonType.None)
            {
                SecondaryType.Text = player.SecondaryType.ToString();
            }
        }

        private void btn_RunClicked(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("If you run this will count as a lost.\nAre you sure you want to give up?", "Give Up", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                Winner winnerWindow = new Winner(npc);
                winnerWindow.Show();
                this.Close();
            }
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
            const int ADJUSTDEFENSE = 20;
            int totalAttackDamage;
            if (offender.MoveSet[attack].StatType == "PhysicalAttack")
                totalAttackDamage = (int)(defender.TakeDamage(offender.MoveSet[attack], offender) - (defender.PhysicalDefenseStat / ADJUSTDEFENSE));
            else
                totalAttackDamage = (int)(defender.TakeDamage(offender.MoveSet[attack], offender) - (defender.SpecialDefenseStat / ADJUSTDEFENSE));
            return totalAttackDamage;
        }
        private void Attack1_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK1 = 0;
            npc.HP -= AdjustAttack(npc, player, ATTACK1);
            NPCHealthBar.Value = npc.HP;
            Btn_ReturnClick(sender, e);
            NPCTurn();
            HealthBar.Value = player.HP;
            CheckWin();
        }

        private void Attack2_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK2 = 1;
            npc.HP -= AdjustAttack(npc, player, ATTACK2);
            NPCHealthBar.Value = npc.HP;
            Btn_ReturnClick(sender, e);
            NPCTurn();
            HealthBar.Value = player.HP;
            CheckWin();

        }

        private void Attack3_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK3 = 2;
            npc.HP -= AdjustAttack(npc, player, ATTACK3);
            NPCHealthBar.Value = npc.HP;
            Btn_ReturnClick(sender, e);
            NPCTurn();
            HealthBar.Value = player.HP;
            CheckWin();
        }

        private void Attack4_Click(object sender, RoutedEventArgs e)
        {
            const int ATTACK4 = 3;
            npc.HP -= AdjustAttack(npc, player, ATTACK4);
            NPCHealthBar.Value = npc.HP;
            Btn_ReturnClick(sender, e);
            NPCTurn();
            HealthBar.Value = player.HP;
            CheckWin();
        }
        private void NPCTurn()
        {
            Random randomAction = new Random();
            int action = randomAction.Next(0, 1);
            Random randomAttack = new Random();
            const int MINHEALEDHP = 75;
            const int MIDHEALEDHP = 50;
            const int MAXHEALEDHP = 25;
            const int TEN_PERCENT = 10;
            const int THIRTY_PERCENT = 30;
            const int FIFTY_PERCENT = 50;
            if (action == 0)
            {
                player.HP -= AdjustAttack(player, npc, randomAttack.Next(0, npc.MoveSet.Length));
            }
            else
            {
                if (npc.HP >= MINHEALEDHP)
                {
                    Random random = new Random();
                    npc.HP += random.Next(0, TEN_PERCENT);
                }
                else if (npc.HP < MINHEALEDHP && player.HP >= MIDHEALEDHP)
                {
                    Random random = new Random();
                    npc.HP += random.Next(TEN_PERCENT, THIRTY_PERCENT);
                }
                else if (npc.HP <= MAXHEALEDHP)
                {
                    Random random = new Random();
                    npc.HP += random.Next(THIRTY_PERCENT, FIFTY_PERCENT);
                }
            }
        }
        private void RestButton_Click(object sender, RoutedEventArgs e)
        {
            const int MINHEALEDHP = 75;
            const int MIDHEALEDHP = 50;
            const int MAXHEALEDHP = 25;
            const int TEN_PERCENT = 10;
            const int THIRTY_PERCENT = 30;
            const int FIFTY_PERCENT = 50;
            if (player.HP >= MINHEALEDHP)
            {
                Random random = new Random();
                player.HP += random.Next(0, TEN_PERCENT);
            }
            else if (player.HP < MINHEALEDHP && player.HP >= MIDHEALEDHP)
            {
                Random random = new Random();
                player.HP += random.Next(TEN_PERCENT, THIRTY_PERCENT);
            }
            else if (player.HP <= MAXHEALEDHP)
            {
                Random random = new Random();
                player.HP += random.Next(THIRTY_PERCENT, FIFTY_PERCENT);
            }
            HealthBar.Value = player.HP;
            NPCTurn();
            CheckWin();
        }
        private void CheckWin()
        {
            if (player.HP <= 0)
            {
                Stats.Losses++;
                Winner winnerWindow = new Winner(npc);
                winnerWindow.Show();
                this.Close();
                npc = null;
                player = null;
            }
            else if (npc.HP <= 0)
            {
                Stats.Wins++;
                Winner winnerWindow = new Winner(player);
                winnerWindow.Show();
                this.Close();
                npc = null;
                player = null;
            }
        }
    }
}
