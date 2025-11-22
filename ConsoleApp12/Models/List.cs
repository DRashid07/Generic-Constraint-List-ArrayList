namespace ConsoleApp12.Models
{
    public class List<T>
    {
        private T[] _items;
        public int Capacity =>_items.Length;
        public int Count { get; private set; }
        public List()
        {
            _items = new T[4];
        }
        public void Add(T item)
        {
            if (Count == Capacity)
                Resize();

            _items[Count] = item;
            Count++;
        }

        private void Resize()
        {
            throw new NotImplementedException();
        }

        public void Clear()
        { 
            _items= new T[0];
            Count = 0;
        }
        public bool Exist(T item)
        {
            for (int i = 0; i < _items.Length; i++)
                {
                if (_items[i].Equals(item)) return true;
                }
            return false;
        }
        public bool Remove(T item)
        {
            int index = -1;
            for(int i=0; i <Count;i++)
            {
                if (_items[i].Equals(item))
                {
                    index = i; break;
                }
            }
            if (index == -1)
            {
                return false;
            }
            for (int i = index; i < Count - 1; i++)
                _items[i] = _items[i + 1];

            Count--;
            return true;
        }
        public void Reverse(T item)
        {
            for(int i = 0;i < Count/2;i++)
            {
                T temp = _items[i];
                _items[i] = _items[Count-1-i];
                _items[Count-1-i] = temp;
            }
        }
    }
}
