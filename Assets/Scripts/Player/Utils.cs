using Mir.Util;
using UnityEngine;

namespace Mir.Player
{
    public class Utils : MonoBehaviour
    {
        public static Utils Instance;

        public StateMachine stateMachine;

        [field: SerializeField] public int health { get; private set; }
        [SerializeField] private int maxHealth;
        public int criticalHealth { get; private set; }
        public bool isHealthCritic { get; private set; }

        /// <summary>
        /// Right = 1, Left = -1
        /// </summary>
        private int facing;

        void Awake()
        {
            // Init instance
            if (Instance != null)
            {
                Debug.LogError("Found more than one Player Utils in the scene. There should only be one InputManager per scene.");
            }
            Instance = this;
        }

        private void Start()
        {
            health = maxHealth;
            criticalHealth = 20;
            facing = 1;
        }

        public void UpdateHealth(int health)
        {
            this.health = health;

            if (isHealthCritic)
            {
                isHealthCritic = health <= criticalHealth;

                if (!isHealthCritic)
                {
                    GameEventsManager.Instance.OnPlayerNoLongerCriticHealth();
                }
            }

            isHealthCritic = health <= criticalHealth;

            if (health > maxHealth) Debug.Log($"Current player health is greater than max player healt ({maxHealth})");

            if (isHealthCritic)
            {
                GameEventsManager.Instance.OnPlayerCriticHealth();
            }

            if (health <= 0)
            {
                GameEventsManager.Instance.OnPlayerDeath();
            }
        }

        public void MakeDamage(int damage)
        {
            UpdateHealth(health - damage);
        }

        public void Heal(int heal)
        {
            UpdateHealth(health + heal);
        }

        public int Facing
        {
            get
            {
                return facing; 
            }

            set
            {
                if (value != facing) transform.Rotate(0f, 180f, 0f);

                facing = value;
            }
        }
    }
}