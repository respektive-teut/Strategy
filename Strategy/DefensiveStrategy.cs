using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy
{

    public class DefensiveStrategy : IBattleStrategy
    {
        public string GetStrategyName()
        {
            return "Захисна стратегія";
        }

        public string GetWeapon()
        {
            return "Щит";
        }

        public void Attack(double enemyDistance)
        {
            MessageBox.Show("Обережна атака!");
        }

        public void Defend(double enemyDistance)
        {
            MessageBox.Show("Сильний захист!");
        }

        public void UseSpecialAbility()
        {
            MessageBox.Show("Спецуміння: Броня!");
        }
    }
}
