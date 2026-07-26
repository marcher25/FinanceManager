using FinanceManager;
using Xunit;

namespace FinanceManager.Tests
{
    public class BillTests
    {
        [Fact]
        public void TryCreate_WithValidValues_ReturnsBillWithExpectedValues( )
        {
            bool result = Bill.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, 1, out Bill? bill, out string message);

            Assert.True( result );
            Assert.NotNull( bill );

            Assert.Equal( "Mobile contract", bill!.Name );
            Assert.Equal( "Personal phone", bill.Description );
            Assert.Equal( 45m, bill.Amount );
            Assert.Equal( "O2", bill.Vendor );
            Assert.Equal( 15, bill.PaymentDay );
            Assert.Equal( 1, bill.PaymentIntervalMonths );
        }
    }
}