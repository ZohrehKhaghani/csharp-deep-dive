namespace GenericsLab
{
    public class GenericCollection<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            _items.Add(item);            
        }
        public T Get(int index)
        {
            return _items[index];
        }
        
        public int Count => _items.Count;
    }
}
