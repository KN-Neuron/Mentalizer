using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SO.UseCases.VS_Game
{

    [CreateAssetMenu(fileName = "Enemy", menuName = "ScriptableObjects/UseCases/VS_Game/EnemyData", order = 1)]
    public class EnemyData : ScriptableObject
    {
        public float Health;
        public float Experience;
        public GameObject ExperienceOrb;
    }
}