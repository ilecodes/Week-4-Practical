using MyTestLibrary;
namespace MyCalculatorTests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Add_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new Calculator();
            double a = 10;
            double b = 20;

            // Act
            double result = calculator.Add(a, b);

            // Assert
            Assert.AreEqual(30, result);
        }

        [TestMethod]
        public void Subtract_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new Calculator();
            double a = 20;
            double b = 10;

            // Act
            double result = calculator.Subtract(a, b);

            // Assert
            Assert.AreEqual(10, result);
        }

        [TestMethod]
        public void Multiply_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new Calculator();
            double a = 10;
            double b = 5;

            // Act
            double result = calculator.Multiply(a, b);

            // Assert
            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void Divide_ReturnsCorrectResult()
        {

            // Arrange
            var calculator = new Calculator();
            double a = 10;
            double b = 2;

            // Act
            double result = calculator.Divide(a, b);

            // Assert
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Divide_NegativeNumbers_ReturnsCorrectResult()
        {

            // Arrange
            var calculator = new Calculator();
            double a = -5;
            double b = -1;

            // Act
            double result = calculator.Divide(a, b);

            // Assert
            Assert.AreEqual(5, result);
        }
        [TestMethod]
        public void Divide_PositiveByNegative_ReturnsCorrectResult() { 
            
            //Arrange
            var calculator = new Calculator();
            double a = 10;
            double b = -5;

            //Act
            double result = calculator.Divide(a, b);

            // Assert
            Assert.AreEqual(-2, result);

        }
        //[TestMethod]
        //public void Divide_ByZero_ThrowsException()
        //{
        //    //Arrange
        //    var calculator = new Calculator();
        //    int a = 0;
        //    int b = 0;
           
        //    // Act  (together)
        //    // Assert
        //    Assert.ThrowsException<DivideByZeroException>(() => calculator.Divide(a, b));
        //   // THESE PEOPLE WANTED ME TO CHECK FOR A ZERO EXCEPTION BUT THE DATA TYPES ARE DOUBLE LIKE THAT DOESNT WORK AND I WAS STUCK IN A LOOPHOLE BCUZ I TRUSTED THEM THE FLIP LIKE HELLO
        //}
        [TestMethod]
        public void Add_LargeNumbers_ReturnsCorrectResult()
        {
            //Arrange
            var calculator = new Calculator();
            double a = double.MaxValue;
            double b = 0;

            //Act
            double result = calculator.Add(a, b);
            
            //Assert
            Assert.AreEqual(double.MaxValue, result);
        }
        [TestMethod]
        public void Divide_SmallNumbers_ReturnsCorrectResult()
        {
            //Arrange
            var calculator = new Calculator();
            double a = double.MinValue;
            double b = 1;

            //Act
            double result = calculator.Divide(a, b);
            //Assert
            Assert.AreEqual(double.MinValue, result);
        }
        [TestMethod]
        public void Subtract_NegativeNumbers_ReturnsCorrectResult()
        {
            //Arrange
            var calculator=new Calculator();
            double a = -6;
            double b = -4;

            //Act
            double result = calculator.Subtract(a, b);

            //Assert
            Assert.AreEqual(-2, result);
        }
        [TestMethod]
        public void Multiply_MixedSignNumbers_ReturnsCorrectResult()
        {
            //Arrange
            var calculator=new Calculator();
            double a = -10;
            double b = 5;

            //Act
            double result = calculator.Multiply(a, b);
            
            //Assert
            Assert.AreEqual(-50, result);
        }
    }
}
