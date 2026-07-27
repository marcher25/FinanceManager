using FinanceManager;
using Xunit;

namespace FinanceManager.Tests
{
    public class RecurringPaymentTests
    {
        [Fact]
        public void TryCreate_WithValidValues_ReturnsBillWithExpectedValues( )
        {
            bool result = RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, PaymentDirection.Incoming, 1, out RecurringPayment? bill, out string message);

            Assert.True( result );
            Assert.NotNull( bill );

            Assert.Equal( "Mobile contract", bill!.Name );
            Assert.Equal( "Personal phone", bill.Description );
            Assert.Equal( 45m, bill.Amount );
            Assert.Equal( "O2", bill.PartyName );
            Assert.Equal( 15, bill.PaymentDay );
            Assert.Equal( 1, bill.PaymentIntervalMonths );
        }

        [Fact]
        public void TryCreate_WithEmptyPartyName_ReturnsFalse( )
        {
            bool result = RecurringPayment.TryCreate("Mobile contract", "Personal phone", 45m, string.Empty, 15, PaymentDirection.Incoming, 1, out RecurringPayment? bill, out string message );

            Assert.False( result );
            Assert.Null( bill );
            Assert.Equal( "PartyName name cannot be empty.", message );
        }

        [Fact]
        public void TryChangePartyName_WithValidPartyName_TrimsAndChangesPartyName( )
        {
            RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, PaymentDirection.Incoming, 1, out RecurringPayment? bill, out _ );

            bool result = bill!.TryChangePartyName("  EE  ", out string message);

            Assert.True( result );
            Assert.Equal( "EE", bill.PartyName );
            Assert.Equal( "Successfully changed PartyName name.", message );
        }

        [Fact]
        public void TryChangePartyName_WithInvalidPartyName_DoesNotChangeOriginalPartyName( )
        {
            RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2",
                15, PaymentDirection.Incoming, 1, out RecurringPayment? bill, out _ );

            bool result = bill!.TryChangePartyName( string.Empty, out string message );

            Assert.False( result );
            Assert.Equal( "O2", bill.PartyName );
            Assert.Equal( "PartyName name cannot be empty.", message );
        }

        [Theory]
        [InlineData( PaymentDirection.Incoming )]
        [InlineData( PaymentDirection.Outgoing )]
        public void TryCreate_WithValidDirection_StoresDirection(
    PaymentDirection direction )
        {
            bool result = RecurringPayment.TryCreate( "Monthly payment", "Test payment", 100m, "Test organisation", 15, direction, 1, out RecurringPayment? payment, out _);

            Assert.True( result );
            Assert.NotNull( payment );
            Assert.Equal( direction, payment!.Direction );
        }
    }
}