using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Local.Airport_Game
{
    public class SuitcaseManager : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _suitcaseItemPrefab;
        [SerializeField] private List<GameObject> _suitcaseBadItemPrefab;
        [SerializeField] private BoxCollider2D _spawnArea;


        private List<GameObject> _suitcaseItems = new List<GameObject>();



        private void Start()
        {
            /*        SpawnSuitcaseItems(10,0);*/
        }

        public void SpawnSuitcaseItems(int number, int dangerousItemCount)
        {
            if (_spawnArea == null)
            {
                Debug.LogWarning("No spawn area assigned.");
                return;
            }

            for (int i = 0; i < number; i++)
            {
                GameObject itemPrefab;
                
                if (dangerousItemCount>0)
                {
                    itemPrefab = _suitcaseBadItemPrefab[Random.Range(0, _suitcaseBadItemPrefab.Count)];
                    dangerousItemCount--;
                }
                else
                {
                    itemPrefab = _suitcaseItemPrefab[Random.Range(0, _suitcaseItemPrefab.Count)];
                }
           
                GameObject spawnedItem = Instantiate(itemPrefab);
                spawnedItem.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));

                // Get item's collider for size reference
                Collider2D itemCollider = spawnedItem.GetComponent<Collider2D>();
                if (itemCollider == null)
                {
                    Debug.LogWarning("Suitcase item has no Collider2D.");
                    Destroy(spawnedItem);
                    continue;
                }

                // Position the item within bounds, ensuring it fits entirely inside
                Vector2 randomPosition = GetRandomPositionWithinBounds(_spawnArea, itemCollider.bounds.size);

                spawnedItem.transform.position = randomPosition;
                spawnedItem.transform.SetParent(transform);
                _suitcaseItems.Add(spawnedItem);
            }
        }

        private IEnumerator MoveSuitcase()
        {
            while(true)
            {
                transform.position += new Vector3(1, 0, 0);
            }
        }

        public void ClearSuitcaseItems()
        {
            foreach (GameObject item in _suitcaseItems)
            {
                Destroy(item);
            }
            _suitcaseItems.Clear();
        }

        private Vector2 GetRandomPositionWithinBounds(BoxCollider2D area, Vector3 itemSize)
        {
            Bounds bounds = area.bounds;
            float xMin = bounds.min.x + itemSize.x / 2;
            float xMax = bounds.max.x - itemSize.x / 2;
            float yMin = bounds.min.y + itemSize.y / 2;
            float yMax = bounds.max.y - itemSize.y / 2;

            float x = Random.Range(xMin, xMax);
            float y = Random.Range(yMin, yMax);

            return new Vector2(x, y);
        }
    }

}


