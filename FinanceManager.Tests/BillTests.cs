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

        [Fact]
        public void TryCreate_WithEmptyVendor_ReturnsFalse( )
        {
            bool result = Bill.TryCreate(
        "Mobile contract",
        "Personal phone",
        45m,
        string.Empty,
        15,
        1,
        out Bill? bill,
        out string message);

            Assert.False( result );
            Assert.Null( bill );
            Assert.Equal( "Vendor name cannot be empty.", message );
        }

        [Fact]
        public void TryChangeVendor_WithValidVendor_TrimsAndChangesVendor( )
        {
            Bill.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, 1, out Bill? bill, out _ );

            bool result = bill!.TryChangeVendor("  EE  ", out string message);

            Assert.True( result );
            Assert.Equal( "EE", bill.Vendor );
            Assert.Equal( "Successfully changed vendor name.", message );
        }

        [Fact]
        public void TryChangeVendor_WithInvalidVendor_DoesNotChangeOriginalVendor( )
        {
            Bill.TryCreate( "Mobile contract", "Personal phone", 45m, "O2",
                15, 1, out Bill? bill, out _ );

            bool result = bill!.TryChangeVendor( string.Empty, out string message );

            Assert.False( result );
            Assert.Equal( "O2", bill.Vendor );
            Assert.Equal( "Vendor name cannot be empty.", message );
        }
    }
}