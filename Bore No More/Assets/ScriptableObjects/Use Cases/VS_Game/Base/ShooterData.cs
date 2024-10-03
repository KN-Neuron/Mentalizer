using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SO.UseCases.VS_Game
{

    [CreateAssetMenu(fileName = "ShooterData", menuName = "ScriptableObjects/UseCases/VS_Game/ShooterData", order = 2)]
    public class ShooterData : ScriptableObject
    {
        public float speed = 2f;
        public float damage = 1f;
        public float fireRate = 1f;
        public int amount = 1;
        public GameObject projectilePrefab;
    }

}