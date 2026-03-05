using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSc6_Friday_Lab
{
    /// <summary>
    /// Binary Search Algorithm
    /// Searches a sorted array for a key value.
    /// Time Complexity: O(log n)
    /// Space Complexity: O(1)
    /// Precondition: Array must be sorted in ascending order
    /// </summary>
    public class BinarySearch
    {
        public int search(int key, int[] elemArray)
        {
            int bottom = 0;
            int top = elemArray.Length - 1;
            int mid;
            int index = -1;
            Boolean found = false;

            while (bottom <= top && found == false)
            {
                mid = (top + bottom) / 2;

                if (elemArray[mid] == key)
                {
                    index = mid;
                    found = true;
                    return index;
                }
                else
                {
                    if (elemArray[mid] < key)
                        bottom = mid + 1;
                    else
                        top = mid - 1;
                }
            }
            return index;
        }
    }
}
