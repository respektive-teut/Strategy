using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Strategy
{

    public class BattleContext
    {
        private IBattleStrategy _strategy;

        public void SetStrategy(IBattleStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecuteAttack(double enemyDistance)
        {
            if (_strategy == null)
            {
                MessageBox.Show("Оберіть стратегію!");
                return;
            }

            _strategy.Attack(enemyDistance);
        }

        public void ExecuteDefend(double enemyDistance)
        {
            if (_strategy == null)
            {
                MessageBox.Show("Оберіть стратегію!");
                return;
            }

            _strategy.Defend(enemyDistance);
        }

        public void ExecuteSpecial()
        {
            if (_strategy == null)
            {
                MessageBox.Show("Оберіть стратегію!");
                return;
            }

            _strategy.UseSpecialAbility();
        }

        public string GetWeapon()
        {
            return _strategy?.GetWeapon();
        }

        public string GetStrategyName()
        {
            return _strategy?.GetStrategyName();
        }
    }
}
