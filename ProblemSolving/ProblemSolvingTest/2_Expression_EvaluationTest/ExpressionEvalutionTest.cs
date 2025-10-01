namespace TestExpression
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            string strExpression = "3 + (2 * 4) - 5 / (1 + 1)";

            double dResult = ExpressionEvaluation.Expression(strExpression);
            Assert.AreEqual(8.5, dResult);
        }

        [TestMethod]
        public void TestMethod2()
        {
            string strExpression = "5 * (9 - 6)";

            double dResult = ExpressionEvaluation.Expression(strExpression);
            Assert.AreEqual(15, dResult);
        }
    }
}