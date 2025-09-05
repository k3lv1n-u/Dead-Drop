using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace MTAssets.EasyMinimapSystem
{
    [AddComponentMenu("")]
    public class TotalMapSystem : MonoBehaviour
    {
        public static TotalMapSystem instance;
        public GameObject TotalMapCamera;
        public UnityEngine.UI.RawImage MapRendererImage;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            instance = this;
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
