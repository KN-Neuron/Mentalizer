using System;
using UnityEngine;

namespace Local.VS_Game
{
    public class ExperienceOrb : MonoBehaviour, IExperienceObject
    {
        public float Experience
        {
            get => _experience;
            set
            {
                _experience = value;
            }
        }

        private float _experience;
        private ExperienceOrb _targetOrb;
        [SerializeField] private float _mergeSpeed = 3f; 

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<ExperienceSystem>().AddExperience(Experience);
                SpawnManager.Instance.ReturnOrbToPool(this);
            }
        }


        private void OnDisable()
        {
            _experience = 0f;
            _targetOrb = null;
            transform.localScale = Vector3.one;
        }

        public void SetTargetOrb(ExperienceOrb target)
        {
            _targetOrb = target;
        }

    }
}
