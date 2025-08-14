
using Xunit;
using SortAlgorithm;
namespace Tests
{
    public class SortingAlgorithmTests
    {
        [Theory]
        [InlineData(new int[] { 5, 2, 9, 1, 5, 6 }, new int[] { 1, 2, 5, 5, 6, 9 })]
        [InlineData(new int[] { }, new int[] { })]
        [InlineData(new int[] { 1 }, new int[] { 1 })]
        [InlineData(new int[] { 2, 1 }, new int[] { 1, 2 })]
        public void BubbleSort_SortsCorrectly(int[] input, int[] expected)
        {
            var sorter = new BubbleSort();
            sorter.Sort(input);
            Assert.Equal(expected, input);
        }

        [Theory]
        [InlineData(new int[] { 5, 2, 9, 1, 5, 6 }, new int[] { 1, 2, 5, 5, 6, 9 })]
        [InlineData(new int[] { }, new int[] { })]
        [InlineData(new int[] { 1 }, new int[] { 1 })]
        [InlineData(new int[] { 2, 1 }, new int[] { 1, 2 })]
        public void InsertionSort_SortsCorrectly(int[] input, int[] expected)
        {
            var sorter = new InsertionSort();
            sorter.Sort(input);
            Assert.Equal(expected, input);
        }

        [Theory]
        [InlineData(new int[] { 5, 2, 9, 1, 5, 6 }, new int[] { 1, 2, 5, 5, 6, 9 })]
        [InlineData(new int[] { }, new int[] { })]
        [InlineData(new int[] { 1 }, new int[] { 1 })]
        [InlineData(new int[] { 2, 1 }, new int[] { 1, 2 })]
        public void SelectionSort_SortsCorrectly(int[] input, int[] expected)
        {
            var sorter = new SelectionSort();
            sorter.Sort(input);
            Assert.Equal(expected, input);
        }
    }
}