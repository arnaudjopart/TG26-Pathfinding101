using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Views
{
    public class MouseInputView : MonoBehaviour
    {
        private static readonly int Vector5 = Shader.PropertyToID("_Vector3");
        private static readonly int Texture2D1 = Shader.PropertyToID("_Texture2D");
        private Material _gridMaterial;
        [SerializeField ]private MeshRenderer _gridRenderer;
        private Camera _camera;
        private Plane _plane;

        private Texture2D _gridTexture;
        private void Awake()
        {
            _camera = Camera.main;
            _gridMaterial = _gridRenderer.material;
            _plane = new Plane(Vector3.up, Vector3.zero);
            _gridTexture = new Texture2D(32, 32);
            //_gridTexture.mainTexture = _gridTexture;
            _gridTexture.filterMode = FilterMode.Point;
            _gridTexture.wrapMode = TextureWrapMode.Clamp;
            
            
            for (int y = 0; y < _gridTexture.height; y++)
            {
                for (int x = 0; x < _gridTexture.width; x++)
                {
                    //Color color = ((x & y) != 0 ? Color.white : Color.black);
                    _gridTexture.SetPixel(x, y, Color.black);
                }
            }
            _gridTexture.Apply();
            _gridMaterial.SetTexture(Texture2D1, _gridTexture);
            
            
        }

        private void Update()
        {
            var mousePosition = Mouse.current.position.ReadValue();
            var ray = _camera.ScreenPointToRay(mousePosition);

            if (_plane.Raycast(ray, out var distance))
            {
                var point = ray.GetPoint(distance);
                Debug.Log(point);
                
                //_gridMaterial.SetVector(Vector5, point);
                _gridTexture.SetPixel((int)5, (int)5, Color.white);
                _gridTexture.SetPixel((int)0, 0, Color.white);
                //_gridTexture.SetPixel((int)(point.x+.5f), (int)(point.z+.5f), Color.white);
                _gridTexture.Apply();
                _gridMaterial.SetTexture(Texture2D1, _gridTexture);
            }
        }
    }
}