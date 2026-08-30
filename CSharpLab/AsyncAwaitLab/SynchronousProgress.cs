namespace AsyncAwaitLab
{
    public class SynchronousProgress<T> : IProgress<T>
    {
        private readonly EventHandler<T> _handler;

        public SynchronousProgress(EventHandler<T> handler)
        {
            _handler = handler;
        }

        public void Report(T value)
        {
            _handler(this, value);
        }
    }
}
