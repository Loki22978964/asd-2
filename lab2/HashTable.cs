using System;

namespace lab2
{
    public enum SlotStatus { Empty, Occupied, Deleted }

    public class HashTable<TKey, TValue>
    {
        private struct Entry
        {
            public TKey Key;
            public TValue Value;
            public SlotStatus Status;
        }

        private Entry[] _table;
        public int Capacity { get; private set; }

        public HashTable(int capacity)
        {
            Capacity = capacity;
            _table = new Entry[capacity];
            for (int i = 0; i < capacity; i++) _table[i].Status = SlotStatus.Empty;
        }

        private int GetIndex(TKey key)
        {
            double k = Math.Abs(Convert.ToDouble(key));
            const double A = 0.6180339887; 
            double fractionalPart = (k * A) % 1;
            return (int)Math.Floor(Capacity * fractionalPart);
        }

        public bool Add(TKey key, TValue value, bool handleCollision)
        {
            int index = GetIndex(key);

            if (_table[index].Status != SlotStatus.Occupied)
            {
                _table[index] = new Entry { Key = key, Value = value, Status = SlotStatus.Occupied };
                return true;
            }

            if (!handleCollision) return false;

            int startIndex = index;
            index = (index + 1) % Capacity;

            while (index != startIndex)
            {
                if (_table[index].Status != SlotStatus.Occupied)
                {
                    _table[index] = new Entry { Key = key, Value = value, Status = SlotStatus.Occupied };
                    return true;
                }
                index = (index + 1) % Capacity;
            }

            return false;
        }

        public void RemoveByLength(double threshold)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (_table[i].Status == SlotStatus.Occupied && _table[i].Value is Model.Vector v)
                {
                    if (v.Length > threshold)
                    {
                        Console.WriteLine($"Видаляємо: {v} (Довжина {v.Length:F2} > {threshold})");
                        _table[i].Status = SlotStatus.Deleted; 
                    }
                }
            }
        }

        public void PrintTable()
        {
            Console.WriteLine($"\n{"Index",-8} | {"Key (Angle)",-12} | {"Status",-10} | {"Value"}");
            Console.WriteLine(new string('-', 60));
            for (int i = 0; i < Capacity; i++)
            {
                string keyStr = _table[i].Status == SlotStatus.Occupied ? $"{_table[i].Key,11:F2}" : "<none>";
                string valStr = _table[i].Status == SlotStatus.Occupied ? _table[i].Value.ToString() : "";
                Console.WriteLine($"{i,-8} | {keyStr,-12} | {_table[i].Status,-10} | {valStr}");
            }
        }
    }
}