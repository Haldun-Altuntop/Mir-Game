using System;
using UnityEngine;

public class GameEventsManager : MonoBehaviour
{
    public static GameEventsManager Instance;

    private bool isCriticHealthFunctionInvoked = false;

    void Start()
    {
        // Init instance
        if (Instance != null)
        {
            Debug.LogError("Found more than one GameEventsManager in the scene. There should only be one InputManager per scene.");
        }
        Instance = this;
    }

    public event Action onPlayerCriticHealth;
    public void OnPlayerCriticHealth()
    {
        if (isCriticHealthFunctionInvoked) return;

        if (onPlayerCriticHealth != null) onPlayerCriticHealth();

        isCriticHealthFunctionInvoked = true;
    }

    public event Action onPlayerNoLongerCriticHealth;
    public void OnPlayerNoLongerCriticHealth()
    {
        if (!isCriticHealthFunctionInvoked) return;

        if (onPlayerNoLongerCriticHealth != null) onPlayerNoLongerCriticHealth();

        isCriticHealthFunctionInvoked = false;
    }

    public event Action onPlayerDeath;
    public void OnPlayerDeath()
    {
        if (onPlayerDeath != null) onPlayerDeath();
    }
}
