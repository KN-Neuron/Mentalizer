using System;

namespace Local.BNMManager.Classifier.Runtimes
{
    public static class AvailableRuntimes
    {
        public static Type[] Runtimes { get; } ={
            typeof(OnnxRuntime),
            typeof(TFRuntime) 
        };
    }
}