using Mir.Player;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    void Start()
    {
        // Init instance
        if (Instance != null)
        {
            Debug.LogError("Found more than one PlayerManager in the scene. There should only be one InputManager per scene.");
        }
        Instance = this;
    }

    void Update()
    {

    }
}
