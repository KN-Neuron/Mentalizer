using System;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    public static class AvailablePPEffects
    {
        public static Type[] PPEffects { get; } ={
            typeof(FilterEffect),
            typeof(NotchFilterEffect),
            // typeof(FFTMagnitudeEffect), TODO: import FFTMagnitudeEffect
            
        };    
    }
}