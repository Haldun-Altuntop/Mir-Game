using Mir.Hortlak;
using UnityEngine;

namespace Mir
{
    public class AttackArea : MonoBehaviour
    {
        private Attack attack;
        private BoxCollider2D bc;

        private void Start()
        {
            bc = GetComponent<BoxCollider2D>();
            attack = GetComponentInParent<Attack>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player")) {
                Player.Utils.Instance.MakeDamage(attack.attackDamage);
                Debug.Log("Oyuncuya vuruldu");
            }
        }

        public bool Enabled
        {
            get
            {
                return bc.enabled;
            }

            set
            {
                bc.enabled = value;
            }
        }
    }
}
