using System.Collections;

namespace Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        public static void ReverseArrayList(ArrayList list)
        { 
            int n = list.Count;
            for (int i = 0; i < n / 2; i++)
            {
                object temp = list[i];
                list[i] = list[n - i - 1];
                list[n - i - 1] = temp;
            }
        }
        public static List<int> EvenList(List<int> list)
        {
            var evenList = new List<int>();
            foreach (int i in list) {
                if (i%2==0)
                {
                    evenList.Add(i);
                }
            }
            return evenList;
        }
        public static int FirstUniqueChar(string s)
        {

            var freq = new Dictionary<char, int>();

            foreach (char c in s)
            {
                freq[c] = freq.GetValueOrDefault(c) + 1;
            }

            for (int i = 0; i < s.Length; i++)
            {
                if (freq[s[i]] == 1)
                {
                    return i;
                }
            }

            return -1;
        }


    }
}
