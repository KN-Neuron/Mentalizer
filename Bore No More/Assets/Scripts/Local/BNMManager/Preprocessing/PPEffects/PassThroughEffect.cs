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
        private int i = 0;
        public override Tuple<Matrix, bool> ProcessData(Matrix data)
        {
/*            Debug.Log("Processing data in PassThroughEffect for the " + i + "th time...");*/
            i++;
            if (i > 3)
                return new Tuple<Matrix, bool>(data, true);
            return new Tuple<Matrix, bool>(null, false);
        }
    }
}