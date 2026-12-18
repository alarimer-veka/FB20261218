namespace FizzBuzz.Test;

[TestClass]
public sealed class EvaluatorTests
{
    [TestMethod]
    public void NeitherDivisibleByThreeNorFive_ReturnsNumber()
    {
        // arrange

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(1);

        // assert
        Assert.AreEqual("1", result);
    }
}
