using System;
using System.Windows.Forms;

namespace Strategy
{
    public partial class Form1 : Form
    {
        BattleContext context = new BattleContext();

        double playerHP = 100;
        double playerDamage = 20;
        double playerEnergy = 50;

        string enemyName = "Гоблін";
        double enemyHP = 100;
        double enemyDamage = 15;
        double enemyDistance = 10;

        public Form1()
        {
            InitializeComponent();

            comboStrategy.Items.Add("Агресивна");
            comboStrategy.Items.Add("Захисна");
            comboStrategy.Items.Add("Збалансована");

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            labelPlayerInfo.Text =
                "ГРАВЕЦЬ\n" +
                "HP: " + playerHP +
                "\nУрон: " + playerDamage +
                "\nЕнергія: " + playerEnergy;

            labelEnemyInfo.Text =
                "ВОРОГ: " + enemyName +
                "\nHP: " + enemyHP +
                "\nУрон: " + enemyDamage +
                "\nДистанція: " + enemyDistance;
        }

        private void ResetGame()
        {
            playerHP = 100;
            playerDamage = 20;
            playerEnergy = 50;

            enemyHP = 100;
            enemyDamage = 15;
            enemyDistance = 10;

            MessageBox.Show("Гра скинута!");
            UpdateInfo();
        }

        private void EnemyTurn()
        {
            if (enemyHP <= 0 || playerHP <= 0)
                return;

            if (enemyDistance > 2)
            {
                enemyDistance -= 2;
                if (enemyDistance < 0)
                    enemyDistance = 0;
                MessageBox.Show("Ворог наближається!");
            }
            else
            {
                playerHP -= enemyDamage;
                MessageBox.Show("Ворог атакує!");

                if (playerHP <= 0)
                {
                    playerHP = 0;
                    MessageBox.Show("Ви програли!");
                }
            }

            UpdateInfo();
        }

        private void btnSetStrategy_Click(object sender, EventArgs e)
        {
            if (comboStrategy.SelectedIndex == -1)
            {
                MessageBox.Show("Оберіть стратегію!");
                return;
            }

            ResetGame();

            switch (comboStrategy.SelectedIndex)
            {
                case 0:
                    context.SetStrategy(new AggressiveStrategy());
                    playerDamage = 30;
                    break;
                case 1:
                    context.SetStrategy(new DefensiveStrategy());
                    playerDamage = 10;
                    break;
                case 2:
                    context.SetStrategy(new BalancedStrategy());
                    playerDamage = 20;
                    break;
            }

            labelInfo.Text = "Стратегія: " + context.GetStrategyName() +
                             "\nЗброя: " + context.GetWeapon();

            UpdateInfo();
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            double distance;
            if (!double.TryParse(textDistance.Text, out distance))
            {
                MessageBox.Show("Введіть число!");
                return;
            }

            if (playerEnergy <= 0)
            {
                MessageBox.Show("Немає енергії!");
                return;
            }

            playerEnergy -= distance * 0.5;
            if (playerEnergy < 0) playerEnergy = 0;

            enemyDistance -= distance;
            if (enemyDistance < 0) enemyDistance = 0;

            MessageBox.Show("Ви перемістились до ворога!");
            UpdateInfo();

            EnemyTurn();
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            if (context.GetStrategyName() == null)
            {
                MessageBox.Show("Спочатку оберіть стратегію!");
                return;
            }

            if (enemyDistance > 2)
            {
                MessageBox.Show("Ворог занадто далеко!");
                return;
            }

            context.ExecuteAttack(enemyDistance);

            enemyHP -= playerDamage;

            MessageBox.Show($"Ви атакували ворога ({context.GetStrategyName()})!");

            if (enemyHP <= 0)
            {
                enemyHP = 0;
                MessageBox.Show("Ворог переможений!");
                UpdateInfo();
                return;
            }

            UpdateInfo();
            EnemyTurn();
        }

        private void btnDefend_Click(object sender, EventArgs e)
        {
            if (context.GetStrategyName() == null)
            {
                MessageBox.Show("Спочатку оберіть стратегію!");
                return;
            }

            context.ExecuteDefend(enemyDistance);
            MessageBox.Show($"Ви підготувались до захисту ({context.GetStrategyName()})!");

            EnemyTurn();
        }

        private void btnSpecial_Click(object sender, EventArgs e)
        {
            if (context.GetStrategyName() == null)
            {
                MessageBox.Show("Спочатку оберіть стратегію!");
                return;
            }

            if (enemyDistance > 3)
            {
                MessageBox.Show("Занадто далеко для спецуміння!");
                return;
            }

            if (playerEnergy < 10)
            {
                MessageBox.Show("Недостатньо енергії для спецатаки!");
                return;
            }

            playerEnergy -= 10;

            context.ExecuteSpecial();

            enemyHP -= 25;
            MessageBox.Show("Використано спецуміння! Енергія зменшена на 10.");

            if (enemyHP <= 0)
            {
                enemyHP = 0;
                MessageBox.Show("Ворог переможений!");
                UpdateInfo();
                return;
            }

            UpdateInfo();
            EnemyTurn();
        }
    }
}