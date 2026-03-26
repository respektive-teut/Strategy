using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy
{

    public class AggressiveStrategy : IBattleStrategy
    {
        public string GetStrategyName()
        {
            return "Агресивна стратегія";
        }

        public string GetWeapon()
        {
            return "Меч";
        }

        public void Attack(double enemyDistance)
        {
            MessageBox.Show("Потужна атака ворога!");
        }

        public void Defend(double enemyDistance)
        {
            MessageBox.Show("Мінімальний захист!");
        }

        public void UseSpecialAbility()
        {
            MessageBox.Show("Спецуміння: Ярість!");
        }
    }
}
