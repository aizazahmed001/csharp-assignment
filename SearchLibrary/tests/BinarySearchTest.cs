using Microsoft.VisualStudio.TestTools.UnitTesting;
using BSc6_Friday_Lab;

namespace SearchLibrary.Tests
{
    /// <summary>
    /// MC/DC Test Cases for BinarySearch
    ///
    /// Conditions identified:
    /// C1: bottom <= top           (loop continuation)
    /// C2: found == false          (loop continuation)
    /// C3: elemArray[mid] == key   (match condition)
    /// C4: elemArray[mid] < key    (search direction)
    ///
    /// MC/DC requires each condition independently affects outcome.
    /// </summary>
    [TestClass]
    public class BinarySearchTest
    {
        private readonly BinarySearch bs = new BinarySearch();

        // ── GUARD CONDITIONS ──────────────────────────────────────

        [TestMethod]
        [Description("TC01: Empty array returns -1")]
        public void TestEmptyArray()
        {
            int[] arr = { };
            // BinarySearch: top = -1, bottom = 0, loop never enters
            int result = bs.search(5, arr);
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        [Description("TC02: Single element array - key found")]
        public void TestSingleElementFound()
        {
            int[] arr = { 42 };
            int result = bs.search(42, arr);
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        [Description("TC03: Single element array - key not found")]
        public void TestSingleElementNotFound()
        {
            int[] arr = { 42 };
            int result = bs.search(99, arr);
            Assert.AreEqual(-1, result);
        }

        // ── MC/DC: C1 (bottom <= top) ─────────────────────────────

        [TestMethod]
        [Description("TC04: C1=TRUE - key exists, loop executes")]
        public void TestC1True_KeyExists()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = bs.search(5, arr);
            Assert.AreEqual(2, result); // loop enters because bottom <= top
        }

        [TestMethod]
        [Description("TC05: C1=FALSE - key not in array, loop exits")]
        public void TestC1False_KeyNotFound()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = bs.search(99, arr);
            Assert.AreEqual(-1, result); // bottom > top eventually
        }

        // ── MC/DC: C3 (elemArray[mid] == key) ────────────────────

        [TestMethod]
        [Description("TC06: C3=TRUE - key found at middle index")]
        public void TestC3True_FoundAtMid()
        {
            int[] arr = { 2, 4, 6, 8, 10 };
            int result = bs.search(6, arr);
            Assert.AreEqual(2, result); // mid element == key
        }

        [TestMethod]
        [Description("TC07: C3=FALSE - key not at mid, search continues")]
        public void TestC3False_NotAtMid()
        {
            int[] arr = { 2, 4, 6, 8, 10 };
            int result = bs.search(10, arr);
            Assert.AreEqual(4, result); // mid element != key, goes right
        }

        // ── MC/DC: C4 (elemArray[mid] < key) ─────────────────────

        [TestMethod]
        [Description("TC08: C4=TRUE - key in right half, bottom = mid+1")]
        public void TestC4True_SearchRight()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = bs.search(7, arr);
            Assert.AreEqual(3, result); // arr[mid]=5 < 7, goes right
        }

        [TestMethod]
        [Description("TC09: C4=FALSE - key in left half, top = mid-1")]
        public void TestC4False_SearchLeft()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = bs.search(3, arr);
            Assert.AreEqual(1, result); // arr[mid]=5 > 3, goes left
        }

        // ── BOUNDARY / ALL-PATHS ──────────────────────────────────

        [TestMethod]
        [Description("TC10: Key at first index (index 0)")]
        public void TestKeyAtStart()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.AreEqual(0, bs.search(1, arr));
        }

        [TestMethod]
        [Description("TC11: Key at last index")]
        public void TestKeyAtEnd()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            Assert.AreEqual(4, bs.search(9, arr));
        }

        [TestMethod]
        [Description("TC12: Key smaller than all elements")]
        public void TestKeyBelowRange()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(-1, bs.search(5, arr));
        }

        [TestMethod]
        [Description("TC13: Key larger than all elements")]
        public void TestKeyAboveRange()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            Assert.AreEqual(-1, bs.search(100, arr));
        }

        [TestMethod]
        [Description("TC14: Two element array - key found")]
        public void TestTwoElements_Found()
        {
            int[] arr = { 5, 10 };
            Assert.AreEqual(1, bs.search(10, arr));
        }

        [TestMethod]
        [Description("TC15: Large sorted array - key in middle")]
        public void TestLargeArray()
        {
            int[] arr = new int[100];
            for (int i = 0; i < 100; i++) arr[i] = i * 2;
            Assert.AreEqual(50, bs.search(100, arr));
        }
    }
}
