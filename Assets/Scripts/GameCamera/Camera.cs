using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Mir.GameCamera
{
    public class Camera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private FollowMethod followMethod;

        void Start()
        {
            
        }

        void FixedUpdate()
        {
            switch (followMethod)
            {
                case FollowMethod.Linear:
                    LinearFollow();
                    break;

                case FollowMethod.Logarithmic:
                    LogarithmicFollow();
                    break;
            }
        }

        private void LinearFollow()
        {
            Vector3 targetPosition = target.position;
            targetPosition.y = 0;
            targetPosition.z = -10;

            transform.position = targetPosition;
        }

        private void LogarithmicFollow()
        {
            float delta = target.position.x - transform.position.x;

            float camSpeed = CamSpeed(delta);

            Vector3 newPosition = transform.position;
            newPosition.x += camSpeed * Time.deltaTime;

            transform.position = newPosition;
        }

        private float CamSpeed(float x)
        {
            if (x < 0) x = -x;

            float res = (float) Math.Log(x + 0.5f, 2) * 3 + 3;

            if (target.position.x - transform.position.x < 0) res = -res;

            return res;
        }

        enum FollowMethod
        {
            Linear,
            Logarithmic
        }
    }
}