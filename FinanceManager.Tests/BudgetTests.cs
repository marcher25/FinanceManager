using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager.Tests
{
    public class BudgetTests
    {
        [Fact]
        public void AddingIncomingAndOutgoingPayments_CalculatesMonthlyTotals( )
        {
            Budget budget = new Budget();

            RecurringPayment.TryCreate( "Salary", "", 2400m, "Employer", 25, PaymentDirection.Incoming, out RecurringPayment? salary, out _ );

            RecurringPayment.TryCreate( "Car insurance", "", 120m, "Insurance company", 15, PaymentDirection.Outgoing, 12, out RecurringPayment? insurance, out _ );

            budget.TryAddPayment( salary, out _ );
            budget.TryAddPayment( insurance, out _ );

            Assert.Equal( 2400m, budget.MonthlyIncomingTotal );
            Assert.Equal( 10m, budget.MonthlyOutgoingTotal );
            Assert.Equal( 2390m, budget.MonthlyRemaining );
        }
    }
}
