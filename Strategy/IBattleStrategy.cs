using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    public interface IBattleStrategy
    {
        void Attack(double enemyDistance);
        void Defend(double enemyDistance);
        void UseSpecialAbility();
        string GetWeapon();
        string GetStrategyName();
    }
}
