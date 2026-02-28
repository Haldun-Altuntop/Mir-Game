using Mir.Input;
using UnityEngine;

namespace Mir.Manager
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance;

        private InputSystem_Actions InputActions;

        private void Awake()
        {
            // Init instance
            if (Instance != null)
            {
                Debug.LogError("Found more than one InputManager in the scene. There should only be one InputManager per scene.");
            }
            Instance = this;

            // Init input actions

        }

    }
}