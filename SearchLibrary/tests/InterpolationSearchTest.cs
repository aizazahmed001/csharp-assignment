using Microsoft.VisualStudio.TestTools.UnitTesting;
using BSc6_Friday_Lab;

namespace SearchLibrary.Tests
{
    /// <summary>
    /// MC/DC Test Cases for InterpolationSearch
    ///
    /// Conditions identified:
    /// C1: bottom <= top                    (loop bound)
    /// C2: key >= elemArray[bottom]         (lower range check)
    /// C3: key <= elemArray[top]            (upper range check)
    /// C4: bottom == top                    (single element check)
    /// C5: elemArray[bottom] == key         (single element match)
    /// C6: elemArray[pos] == key            (match at interpolated pos)
    /// C7: elemArray[pos] < key             (search direction)
    /// </summary>
    [TestClass]
    public class InterpolationSearchTest
    {
        private readonly InterpolationSearch interp = new InterpolationSearch();

        // ── GUARD CONDITIONS ──────────────────────────────────────

        [TestMethod]
        [Description("TC01: Null array returns -1")]
        public void TestNullArray()
        {
            Assert.AreEqual(-1, interp.search(5, null));
        }

        [TestMethod]
        [Description("TC02: Empty array returns -1")]
        public void TestEmptyArray()
        {
            Assert.AreEqual(-1, interp.search(5, new int[] { }));
        }

        // ── MC/DC: C2 & C3 (range checks) ────────────────────────

        [TestMethod]
        [Description("TC03: C2=FALSE - key below arr[bottom], returns -1")]
        public void TestKeyBelowRange()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(-1, interp.search(5, arr)); // key < arr[0]
        }

        [TestMethod]
        [Description("TC04: C3=FALSE - key above arr[top], returns -1")]
        public void TestKeyAboveRange()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(-1, interp.search(100, arr)); // key > arr[top]
        }

        // ── MC/DC: C4 & C5 (single element subarray) ─────────────

        [TestMethod]
        [Description("TC05: C4=TRUE, C5=TRUE - single element, key matches")]
        public void TestSingleElementFound()
        {
            Assert.AreEqual(0, interp.search(15, new int[] { 15 }));
        }

        [TestMethod]
        [Description("TC06: C4=TRUE, C5=FALSE - single element, no match")]
        public void TestSingleElementNotFound()
        {
            Assert.AreEqual(-1, interp.search(99, new int[] { 15 }));
        }

        // ── MC/DC: C6 (elemArray[pos] == key) ────────────────────

        [TestMethod]
        [Description("TC07: C6=TRUE - key found at interpolated position")]
        public void TestFoundAtInterpolatedPos()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(2, interp.search(30, arr));
        }

        [TestMethod]
        [Description("TC08: C6=FALSE - key not at pos, search continues")]
        public void TestNotAtInterpolatedPos()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(0, interp.search(10, arr));
        }

        // ── MC/DC: C7 (elemArray[pos] < key) ─────────────────────

        [TestMethod]
        [Description("TC09: C7=TRUE - arr[pos] < key, search right half")]
        public void TestSearchRight()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(4, interp.search(50, arr));
        }

        [TestMethod]
        [Description("TC10: C7=FALSE - arr[pos] > key, search left half")]
        public void TestSearchLeft()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(1, interp.search(20, arr));
        }

        // ── BOUNDARY / ALL-PATHS ──────────────────────────────────

        [TestMethod]
        [Description("TC11: Key at first index")]
        public void TestFoundAtStart()
        {
            int[] arr = { 5, 10, 15, 20, 25 };
            Assert.AreEqual(0, interp.search(5, arr));
        }

        [TestMethod]
        [Description("TC12: Key at last index")]
        public void TestFoundAtEnd()
        {
            int[] arr = { 5, 10, 15, 20, 25 };
            Assert.AreEqual(4, interp.search(25, arr));
        }

        [TestMethod]
        [Description("TC13: Key not in array (between existing values)")]
        public void TestNotFound_Between()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(-1, interp.search(25, arr));
        }

        [TestMethod]
        [Description("TC14: Uniformly distributed large array")]
        public void TestUniformDistribution()
        {
            int[] arr = new int[100];
            for (int i = 0; i < 100; i++) arr[i] = i * 10;
            Assert.AreEqual(55, interp.search(550, arr));
        }

        [TestMethod]
        [Description("TC15: Two element array - key found")]
        public void TestTwoElements_Found()
        {
            Assert.AreEqual(1, interp.search(15, new int[] { 5, 15 }));
        }
    }
}
