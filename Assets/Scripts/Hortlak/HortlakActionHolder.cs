using UnityEngine;

namespace Mir.Hortlak
{
    public class HortlakActionHolder : MonoBehaviour
    {
        private Attack attack;

        private void Start()
        {
            attack = GetComponentInParent<Attack>();
        }

        public void EnableAttackArea()
        {
            attack.canMakeDamage = true;
        }

        public void DisableAttackArea()
        {
            attack.canMakeDamage = false;
        }
    }
}
