using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSc6_Friday_Lab
{
    /// <summary>
    /// Interpolation Search Algorithm
    /// Best used on uniformly distributed sorted arrays.
    /// Estimates position using interpolation formula.
    /// Time Complexity: O(log log n) average, O(n) worst case
    /// Space Complexity: O(1)
    /// Precondition: Array must be sorted in ascending order
    /// </summary>
    public class InterpolationSearch
    {
        public int search(int key, int[] elemArray)
        {
            // Guard: null or empty array
            if (elemArray == null || elemArray.Length == 0)
                return -1;

            int bottom = 0;
            int top = elemArray.Length - 1;
            int index = -1;

            while (bottom <= top && key >= elemArray[bottom] && key <= elemArray[top])
            {
                // Single element subarray
                if (bottom == top)
                {
                    if (elemArray[bottom] == key)
                        return bottom;
                    return -1;
                }

                // Interpolation formula to estimate position
                int pos = bottom + ((key - elemArray[bottom]) * (top - bottom))
                          / (elemArray[top] - elemArray[bottom]);

                if (elemArray[pos] == key)
                {
                    index = pos;
                    return index;
                }
                else if (elemArray[pos] < key)
                {
                    bottom = pos + 1;
                }
                else
                {
                    top = pos - 1;
                }
            }
            return index;
        }
    }
}
