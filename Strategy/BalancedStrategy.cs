using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy
{

    public class BalancedStrategy : IBattleStrategy
    {
        public string GetStrategyName()
        {
            return "Збалансована стратегія";
        }

        public string GetWeapon()
        {
            return "Спис";
        }

        public void Attack(double enemyDistance)
        {
            MessageBox.Show("Збалансована атака!");
        }

        public void Defend(double enemyDistance)
        {
            MessageBox.Show("Середній захист!");
        }

        public void UseSpecialAbility()
        {
            MessageBox.Show("Спецуміння: Тактика!");
        }
    }
}
