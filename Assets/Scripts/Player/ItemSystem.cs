using Mir.Input;
using Mir.Player.State;
using System;
using UnityEngine;

namespace Mir.Player
{
    public class ItemSystem : MonoBehaviour
    {
        [field: SerializeField] public int CurrentItemIndex { get; private set; }
        [field: SerializeField] public int ItemsCount { get; private set; }

        private InputSystem_Actions InputActions;

        public static ItemSystem Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("Found more than one Item System in the scene. There should only be one Player State Machine per scene.");
            }
            Instance = this;
        }

        public void Start()
        {
            InputActions = new InputSystem_Actions();
            InputActions.Enable();

            InputActions.Player.Item.started += ItemChange;
        }

        private void ItemChange(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            
            Vector2 deltaVector = obj.ReadValue<Vector2>();
            int delta = (int) deltaVector.y * -1;

            int index_tmp = CurrentItemIndex;
            index_tmp += delta;

            if (index_tmp > ItemsCount) return;
            if (index_tmp < 0) return;

            CurrentItemIndex = index_tmp;

            OnItemChange(CurrentItemIndex);
        }

        public event Action<int> onItemChange;
        public void OnItemChange(int index)
        {
            if (onItemChange != null) onItemChange(index);
        }
    }
}
