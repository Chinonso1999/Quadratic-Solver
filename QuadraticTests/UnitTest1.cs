using Xunit;
using QuadraticApp;

namespace QuadraticTests
{
    public class SolverTests
    {
        [Fact]
        public void TwoRoots_ReturnsTwoValues()
        {
            var result = QuadraticSolver.Solve(1, -3, 2);
            Assert.Equal(2, result.Length);
            Assert.Contains(1, result);
            Assert.Contains(2, result);
        }

        [Fact]
        public void NoRealRoots_ReturnsEmptyArray()
        {
            var result = QuadraticSolver.Solve(1, 0, 1);
            Assert.Empty(result);
        }

        [Fact]
        public void OneRoot_ReturnsSingleValue()
        {
            var result = QuadraticSolver.Solve(1, 2, 1);
            Assert.Single(result);
            Assert.Equal(-1, result[0], 5);
        }

        [Theory]
        [InlineData(1, -3, 2)]
        [InlineData(1, -5, 6)]
        public void Theory_TwoRoots(double a, double b, double c)
        {
            var result = QuadraticSolver.Solve(a, b, c);
            Assert.Equal(2, result.Length);
        }
    }
}