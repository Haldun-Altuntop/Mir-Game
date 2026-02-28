using UnityEngine;

namespace Mir.Background
{
    public class ParallaxBackgroundController : MonoBehaviour
    {
        [SerializeField] private GameCamera.Camera gameCamera;
        [SerializeField] private ParallaxLayer[] parallaxLayers;

        private float lastCamXPosition;

        private void Start()
        {
            parallaxLayers = GetComponentsInChildren<ParallaxLayer>();
        }

        private void FixedUpdate()
        {
            float camSpeed = (gameCamera.transform.position.x - lastCamXPosition) / Time.fixedDeltaTime;

            foreach (ParallaxLayer layer in parallaxLayers)
            {
                Vector3 newLayerPos = layer.transform.position;
                float camDeltaPos = camSpeed * Time.fixedDeltaTime;
                newLayerPos.x += camDeltaPos / layer.parallaxFactor;

                float layerSpeed = (newLayerPos.x - layer.transform.position.x) / Time.fixedDeltaTime;

                layer.transform.position = newLayerPos;

                Vector2 newLayerSize = layer.spriteRenderer.size;
                newLayerSize.x -= layerSpeed * Time.fixedDeltaTime;
                newLayerSize.x += camSpeed * Time.fixedDeltaTime;

                layer.spriteRenderer.size = newLayerSize;
            }

            lastCamXPosition = gameCamera.transform.position.x;
        }
    }
}
