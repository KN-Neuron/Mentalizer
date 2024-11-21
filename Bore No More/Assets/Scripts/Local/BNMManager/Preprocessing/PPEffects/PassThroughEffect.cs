using System;
using Local.BNMManager.DataBus;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    public class PassThroughEffect: PPEffect
    {

        public override string ToString()
        {
            return $"{base.EffectName}";
        }
        public override Tuple<Matrix, bool> ProcessData(Matrix data)
        {
            Debug.Log("Processing data in PassThroughEffect...");
            return new Tuple<Matrix, bool>(data, true);
        }
    }
}