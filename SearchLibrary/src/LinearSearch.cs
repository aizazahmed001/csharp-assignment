using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSc6_Friday_Lab
{
    /// <summary>
    /// Linear Search Algorithm
    /// Searches an array sequentially from index 0.
    /// Works on both sorted and unsorted arrays.
    /// Time Complexity: O(n)
    /// Space Complexity: O(1)
    /// </summary>
    public class LinearSearch
    {
        public int search(int key, int[] elemArray)
        {
            // Guard: null or empty array
            if (elemArray == null || elemArray.Length == 0)
                return -1;

            int index = -1;

            for (int i = 0; i < elemArray.Length; i++)
            {
                if (elemArray[i] == key)
                {
                    index = i;
                    return index;
                }
            }
            return index;
        }
    }
}
