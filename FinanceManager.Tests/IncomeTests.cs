using FinanceManager;
using Xunit;

namespace FinanceManager.Tests
{
    public class IncomeTests
    {
        [Fact]
        public void TryCreate_WithValidValues_ReturnsTrue()
        {
            // Arrange
            bool result = Income.TryCreate("Salary", "Monthly salary", 2500m, 5, 1, out Income? income, out string message);

            // Act

            // Assert
            Assert.True(result);
            Assert.NotNull(income);
            Assert.Equal("Salary", income!.Name);
            Assert.Equal("Monthly salary", income!.Description);
            Assert.Equal(2500m, income!.Amount);
            Assert.Equal(5, income!.PaymentDay);
            Assert.Equal(1, income!.PaymentIntervalMonths);
        }
        [Fact]
        public void TryCreate_WithEmptyName_ReturnsTrue()
        {
            // Arrange
            bool result = Income.TryCreate("", "Monthly salary", 2500m, 5, 1, out Income? income, out string message);

            // Act

            // Assert
            Assert.False(result);
            Assert.Null(income);
            Assert.Equal("Income name cannot be empty.", message);
        }
        [Fact]
        public void TryCreate_WithZeroAmount_ReturnsFalse()
        {
            // Act
            bool result = Income.TryCreate( "Salary", "Monthly salary", 0m, 25, 1, out Income? income, out string message);

            // Assert
            Assert.False(result);
            Assert.Null(income);
            Assert.Equal("Income amount is less than or equal to 0.", message);

        }

        [Fact]
        public void TryCreate_WithNegativeAmount_ReturnsFalse()
        {
            bool result = Income.TryCreate( "Salary", "Monthly salary", -100m, 25, 1, out Income? income, out string message);

            Assert.False(result);
            Assert.Null(income);
            Assert.Equal("Income amount is less than or equal to 0.", message);
        }

        [Fact]
        public void TryCreate_WithSmallPositiveAmount_ReturnsTrue()
        {
            bool result = Income.TryCreate( "Interest", "Small interest payment", 0.01m, 25, 1, out Income? income, out string message);

            Assert.True(result);
            Assert.NotNull(income);
            Assert.Equal(0.01m, income!.Amount);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(29)]
        [InlineData(-1)]
        [InlineData(100)]
        public void TryCreate_WithInvalidPaymentDay_ReturnsFalse(int paymentDay)
        {
            bool result = Income.TryCreate( "Salary", "Monthly salary", 2500m, paymentDay, 1, out Income? income, out string message);

            Assert.False(result);
            Assert.Null(income);
            Assert.Equal( "Payment day is not valid. Enter a value between 1 and 28.", message );
        }

        [Theory]
        [InlineData(1)]
        [InlineData(28)]
        public void TryCreate_WithValidPaymentDay_ReturnsTrue(int paymentDay)
        {
            bool result = Income.TryCreate( "Salary", "Monthly salary", 2500m, paymentDay, 1, out Income? income, out string message );

            Assert.True(result);
            Assert.NotNull(income);
            Assert.Equal(paymentDay, income!.PaymentDay);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-12)]
        public void TryCreate_WithInvalidPaymentInterval_ReturnsFalse(int paymentIntervalMonths)
        {
            bool result = Income.TryCreate( "Salary", "Monthly salary", 2500m, 25, paymentIntervalMonths, out Income? income, out string message);

            Assert.False(result);
            Assert.Null(income);
            Assert.Equal("Payment interval months is not valid. Enter a value between 1 and 24.", message);
        }

        [Fact]
        public void TryChangePaymentDay_WithInvalidDay_DoesNotChangeOriginalValue()
        {
            // Arrange
            Income.TryCreate( "Salary", "Monthly salary", 2500m, 25, 1, out Income? income, out _);

            // Act
            bool result = income!.TryChangePaymentDay(31, out string message);

            // Assert
            Assert.False(result);
            Assert.Equal(25, income.PaymentDay);
        }
        [Fact]
        public void TryChangeName_WithValidName_TrimsAndChangesName()
        {
            // Arrange
            Income.TryCreate( "Salary", "", 2500m, 25, 1, out Income? income, out _);

            // Act
            bool result = income!.TryChangeName( "  New Salary  ", out string message);

            // Assert
            Assert.True( result );
            Assert.Equal( "New Salary", income.Name );
            Assert.Equal( "Succesfully changed income name.", message );
        }

        [Fact]
        public void TryCreate_WithoutPaymentInterval_DefaultsToOneMonth( )
        {
            bool result = Income.TryCreate( "Salary", "", 2500m, 25, out Income? income, out _ );

            Assert.True( result );
            Assert.NotNull( income );
            Assert.Equal( 1, income!.PaymentIntervalMonths );
        }

        [Fact]
        public void TryCreate_WithNullDescription_StoresEmptyDescription( )
        {
            bool result = Income.TryCreate( "Salary", null, 2500m, 25, 1, out Income? income, out string message);

            Assert.True( result );
            Assert.NotNull( income );
            Assert.Equal( string.Empty, income!.Description );
        }

        [Fact]
        public void TryChangeName_WithInvalidName_DoesNotChangeOriginalName( )
        {
            Income.TryCreate( "Salary", "Monthly salary", 2500m, 25, 1, out Income? income, out _ );

            bool result = income!.TryChangeName( string.Empty, out string message);

            Assert.False( result );
            Assert.Equal( "Salary", income.Name );
            Assert.Equal( "Income name cannot be empty.", message );
        }
    }
}