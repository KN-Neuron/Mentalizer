using UnityEngine;
using UnityEngine.UI;

namespace Local.Airport_Game
{


    public class ConveyorBelt : MonoBehaviour
    {
        public RawImage RawImage;
        public float ScrollSpeed = 0.5f;
        private Vector2 _uvOffset;

        private float _currentScrollSpeed= 0f;

        void Update()
        {
            _uvOffset.x += _currentScrollSpeed * Time.deltaTime;
            RawImage.uvRect = new Rect(_uvOffset.x, _uvOffset.y, RawImage.uvRect.width, RawImage.uvRect.height);
        }

        public void StartScrolling()
        {
            _currentScrollSpeed = ScrollSpeed;
        }

        public void StopScrolling()
        {
            _currentScrollSpeed = ScrollSpeed;
        }
    }


}

