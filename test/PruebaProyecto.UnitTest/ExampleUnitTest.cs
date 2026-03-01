namespace PruebaProyecto.UnitTest.Example
{
    public class ExampleUnitTest
    {
        [Fact]
        public void Example_Test_Should_Pass()
        {
            // Arrange
            var expected = true;

            // Act
            var result = true;

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
