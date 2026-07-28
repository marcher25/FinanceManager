using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager
{
    public class Budget
    {
        private readonly List<RecurringPayment> _recurringPayments = new();
        public decimal MonthlyIncomingTotal =>
            _recurringPayments
            .Where( payment => payment.Direction == PaymentDirection.Incoming )
            .Sum( payment => payment.AmountPerMonth );
        public decimal MonthlyOutgoingTotal =>
            _recurringPayments
            .Where( payment => payment.Direction == PaymentDirection.Outgoing )
            .Sum( payment => payment.AmountPerMonth );

        public decimal MonthlyRemaining =>  MonthlyIncomingTotal - MonthlyOutgoingTotal;

        public IReadOnlyCollection<RecurringPayment> RecurringPayments => _recurringPayments.AsReadOnly( );

        public bool TryAddPayment( RecurringPayment? recurringPayment, out string message)
        {
            if (recurringPayment == null)
            {
                message = "Recuring payment was null. Not added to budget.";
                return false;
            }

            _recurringPayments.Add( recurringPayment );

            message = "Recurring payment added to budget.";

            return true;

        }
    }
}
