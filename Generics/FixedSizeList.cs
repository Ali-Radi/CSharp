using System;
using System.Collections.Generic;
using System.Text;

namespace Generics
{
    internal class FixedSizeList
    {
        public int Capacity { get; set; }
        public int lastIndex { get; private set; } = 0;
        public int[] list {  get; set; }
        public FixedSizeList(int capacity)
        {
            Capacity = capacity;
            list = new int[capacity];
        }
        public void Add(int item) {
            if (lastIndex<Capacity)
            {
                list[lastIndex] = item;
            }
            else
                throw new IndexOutOfRangeException("list is full");
        }
        public int Get(int index) {
            if (index<0 || index>=Capacity)
            {
                throw new InvalidOperationException("invalid index");
            }
            return list[index];
        }
    }
}
