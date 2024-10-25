using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class ExperienceOrb : MonoBehaviour, IExperienceObject
    {
        public float Experience { get; set;}



        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                other.GetComponent<ExperienceSystem>().AddExperience(Experience);

                Destroy(gameObject);
            }
        }

    }

}


