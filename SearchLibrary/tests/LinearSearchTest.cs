using Microsoft.VisualStudio.TestTools.UnitTesting;
using BSc6_Friday_Lab;

namespace SearchLibrary.Tests
{
    /// <summary>
    /// MC/DC Test Cases for LinearSearch
    ///
    /// Conditions identified:
    /// C1: elemArray != null AND elemArray.Length != 0  (guard)
    /// C2: i < elemArray.Length                         (loop bound)
    /// C3: elemArray[i] == key                          (match condition)
    /// </summary>
    [TestClass]
    public class LinearSearchTest
    {
        private readonly LinearSearch ls = new LinearSearch();

        // ── GUARD CONDITIONS ──────────────────────────────────────

        [TestMethod]
        [Description("TC01: C1=FALSE (null) - returns -1 immediately")]
        public void TestNullArray()
        {
            int result = ls.search(5, null);
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        [Description("TC02: C1=FALSE (empty) - returns -1 immediately")]
        public void TestEmptyArray()
        {
            int[] arr = { };
            Assert.AreEqual(-1, ls.search(5, arr));
        }

        // ── MC/DC: C2 (i < elemArray.Length) ─────────────────────

        [TestMethod]
        [Description("TC03: C2=TRUE - loop runs, key found")]
        public void TestC2True_LoopRuns()
        {
            int[] arr = { 4, 7, 2, 9, 1 };
            Assert.AreEqual(2, ls.search(2, arr));
        }

        [TestMethod]
        [Description("TC04: C2=FALSE - loop exhausted, key not found")]
        public void TestC2False_LoopExhausted()
        {
            int[] arr = { 4, 7, 2, 9, 1 };
            Assert.AreEqual(-1, ls.search(99, arr));
        }

        // ── MC/DC: C3 (elemArray[i] == key) ──────────────────────

        [TestMethod]
        [Description("TC05: C3=TRUE - match at first element, return immediately")]
        public void TestC3True_MatchFirst()
        {
            int[] arr = { 10, 20, 30, 40 };
            Assert.AreEqual(0, ls.search(10, arr));
        }

        [TestMethod]
        [Description("TC06: C3=FALSE always - no match, return -1")]
        public void TestC3False_NoMatch()
        {
            int[] arr = { 10, 20, 30, 40 };
            Assert.AreEqual(-1, ls.search(99, arr));
        }

        // ── BOUNDARY / ALL-PATHS ──────────────────────────────────

        [TestMethod]
        [Description("TC07: Key at index 0")]
        public void TestFoundAtStart()
        {
            int[] arr = { 5, 3, 8, 1 };
            Assert.AreEqual(0, ls.search(5, arr));
        }

        [TestMethod]
        [Description("TC08: Key at last index")]
        public void TestFoundAtEnd()
        {
            int[] arr = { 5, 3, 8, 1 };
            Assert.AreEqual(3, ls.search(1, arr));
        }

        [TestMethod]
        [Description("TC09: Key in the middle")]
        public void TestFoundInMiddle()
        {
            int[] arr = { 5, 3, 8, 1 };
            Assert.AreEqual(2, ls.search(8, arr));
        }

        [TestMethod]
        [Description("TC10: Single element - found")]
        public void TestSingleFound()
        {
            Assert.AreEqual(0, ls.search(7, new int[] { 7 }));
        }

        [TestMethod]
        [Description("TC11: Single element - not found")]
        public void TestSingleNotFound()
        {
            Assert.AreEqual(-1, ls.search(3, new int[] { 7 }));
        }

        [TestMethod]
        [Description("TC12: Duplicate values - returns first occurrence")]
        public void TestDuplicateValues()
        {
            int[] arr = { 3, 5, 3, 7 };
            Assert.AreEqual(0, ls.search(3, arr));
        }

        [TestMethod]
        [Description("TC13: Negative numbers")]
        public void TestNegativeNumbers()
        {
            int[] arr = { -10, -5, 0, 5, 10 };
            Assert.AreEqual(1, ls.search(-5, arr));
        }

        [TestMethod]
        [Description("TC14: Unsorted array - linear search still works")]
        public void TestUnsortedArray()
        {
            int[] arr = { 9, 3, 7, 1, 5 };
            Assert.AreEqual(2, ls.search(7, arr));
        }
    }
}
