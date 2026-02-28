using UnityEngine;

namespace Mir.Background
{
    public class ParallaxLayer : MonoBehaviour
    {
        [field: SerializeField] public float parallaxFactor { get; private set;  }
        [field: SerializeField] public SpriteRenderer spriteRenderer { get; private set;  }

        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }
}
