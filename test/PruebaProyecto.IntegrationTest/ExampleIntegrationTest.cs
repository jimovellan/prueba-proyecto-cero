namespace PruebaProyecto.IntegrationTest.Example
{
    public class ExampleIntegrationTest
    {
        [Fact]
        public void Example_Integration_Test_Should_Pass()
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
