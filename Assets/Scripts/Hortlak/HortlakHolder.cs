using System.Collections.Generic;
using UnityEngine;

namespace Mir.Hortlak
{
    public class HortlakHolder : MonoBehaviour
    {
        private List<GameObject> hortlaks = new List<GameObject>();
        [SerializeField] private GameObject hortlakPrefab;

        public static HortlakHolder Instance {  get; private set; } // Eðer bir yerde null olursa Property yöntemini dene

        private void Awake()
        {
            if (Instance != null && Instance != this) Debug.LogError("Found more than one HortlakHolder in the scene!");
            Instance = this;
        }

        private void Start()
        {
            
        }

        public void Spawn(Vector2 spawnPosition)
        {
            GameObject spawnedHortlak = Instantiate(hortlakPrefab);
            spawnedHortlak.transform.SetParent(gameObject.transform);
            spawnedHortlak.transform.localPosition = spawnPosition;
        }
    }
}
