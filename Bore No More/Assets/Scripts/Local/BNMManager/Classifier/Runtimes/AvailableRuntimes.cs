namespace Local.BNMManager.Classifier.Runtimes
{
    public static class AvailableRuntimes
    {
        public static IRuntime[] Runtimes { get; } = {
            new OnnxRuntime(),
            new TFRuntime(),
        };

    }
}