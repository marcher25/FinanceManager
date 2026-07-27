using FinanceManager;
using Xunit;

namespace FinanceManager.Tests
{
    public class RecurringPaymentTests
    {
        [Fact]
        public void TryCreate_WithValidValues_ReturnsRecurringPayementWithExpectedValues( )
        {
            bool result = RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, PaymentDirection.Incoming, 1, out RecurringPayment? recurringPayement, out string message);

            Assert.True( result );
            Assert.NotNull( recurringPayement );

            Assert.Equal( "Mobile contract",    recurringPayement.Name );
            Assert.Equal( "Personal phone",     recurringPayement.Description );
            Assert.Equal( 45m,                  recurringPayement.Amount );
            Assert.Equal( "O2",                 recurringPayement.PartyName );
            Assert.Equal( 15,                   recurringPayement.PaymentDay );
            Assert.Equal( 1,                    recurringPayement.PaymentIntervalMonths );
        }

        [Fact]
        public void TryCreate_WithEmptyPartyName_ReturnsFalse( )
        {
            bool result = RecurringPayment.TryCreate("Mobile contract", "Personal phone", 45m, string.Empty, 15, PaymentDirection.Incoming, 1, out RecurringPayment? recurringPayement, out string message );

            Assert.False( result );
            Assert.Null( recurringPayement );
            Assert.Equal( "PartyName name cannot be empty.", message );
        }

        [Fact]
        public void TryChangePartyName_WithValidPartyName_TrimsAndChangesPartyName( )
        {
            RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2", 15, PaymentDirection.Incoming, 1, out RecurringPayment? recurringPayement, out _ );

            bool result = recurringPayement!.TryChangePartyName("  EE  ", out string message);

            Assert.True( result );
            Assert.Equal( "EE", recurringPayement.PartyName );
            Assert.Equal( "Successfully changed PartyName name.", message );
        }

        [Fact]
        public void TryChangePartyName_WithInvalidPartyName_DoesNotChangeOriginalPartyName( )
        {
            RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 45m, "O2",
                15, PaymentDirection.Incoming, 1, out RecurringPayment? recurringPayement, out _ );

            bool result = recurringPayement!.TryChangePartyName( string.Empty, out string message );

            Assert.False( result );
            Assert.Equal( "O2", recurringPayement.PartyName );
            Assert.Equal( "PartyName name cannot be empty.", message );
        }

        [Theory]
        [InlineData( PaymentDirection.Incoming )]
        [InlineData( PaymentDirection.Outgoing )]
        public void TryCreate_WithValidDirection_StoresDirection( PaymentDirection direction )
        {
            bool result = RecurringPayment.TryCreate( "Monthly payment", "Test payment", 100m, "Test organisation", 15, direction, 1, out RecurringPayment? payment, out _);

            Assert.True( result );
            Assert.NotNull( payment );
            Assert.Equal( direction, payment!.Direction );
        }

        [Fact]
        public void TryCreate_ValidAmount_ExpectingCorrectAmountPerMonth ( )
        {
            RecurringPayment.TryCreate( "Mobile contract", "Personal phone", 120m, "O2",
    15, PaymentDirection.Incoming, 12, out RecurringPayment? recurringPayement, out _ );

            bool result = recurringPayement!.TryChangeAmount( 240, out string message );

            Assert.Equal( 20, recurringPayement.AmountPerMonth );
        }

        [Fact]
        public void TryChangePaymentIntervalMonths_UpdatesAmountPerMonth( )
        {
            RecurringPayment.TryCreate( "Car insurance", "Annual policy", 120m, "Insurance company", 15, PaymentDirection.Outgoing, 12, out RecurringPayment? recurringPayment, out _ );

            bool result = recurringPayment!.TryChangePaymentIntervalMonths( 6, out string message);

            Assert.True( result );
            Assert.Equal( 6, recurringPayment.PaymentIntervalMonths );
            Assert.Equal( 20m, recurringPayment.AmountPerMonth );
        }
    }
}