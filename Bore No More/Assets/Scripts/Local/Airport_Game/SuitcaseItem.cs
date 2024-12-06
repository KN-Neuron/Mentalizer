using UnityEngine;


namespace Local.Airport_Game
{

    public class SuitcaseItem : MonoBehaviour, IClickable
    {
        [SerializeField] private bool _isDangerous = false;
        private Vector3 _offset;
        private Camera _mainCamera;

        public bool IsDangerous => _isDangerous;

        private void Start()
        {
            _mainCamera = Camera.main;
        }

        public void OnClick()
        {
        }

        private void OnMouseEnter()
        {
        }

        private void OnMouseExit()
        {
        }

        private void OnMouseDown()
        {
            OnClick();

            Vector3 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            _offset = transform.position - new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
        }

        private void OnMouseDrag()
        {
            Vector3 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x, mousePosition.y, transform.position.z) + _offset;
        }
    }

}
