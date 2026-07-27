using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager
{
    public class RecurringPayment
    {
        private string     _name;
        private string     _description;
        private decimal    _amount;
        private string     _partyName;
        private int        _paymentDay;
        private int        _paymentIntervalMonths;

        private PaymentDirection _direction;
        private RecurringPayment( string name, string description, decimal amount, string partyName, int paymentDay, PaymentDirection direction, int paymentIntervalMonths = 1 )
        {
            _name = name;
            _description = description;
            _amount = amount;
            _partyName = partyName;
            _paymentDay = paymentDay;
            _paymentIntervalMonths = paymentIntervalMonths;
            _direction = direction;
        }

        public string Name          => _name;
        public string Description   => _description;
        public decimal Amount       => _amount;
        public string PartyName     => _partyName;
        public int PaymentDay       => _paymentDay;
        public int PaymentIntervalMonths => _paymentIntervalMonths;
        public PaymentDirection Direction => _direction;

        public static bool TryCreate( string name, string description, decimal amount, string partyName, int paymentDay, PaymentDirection direction, out RecurringPayment? RecurringPayment, out string message )
        {
            return TryCreate( name, description, amount, partyName, paymentDay, direction, 1, out RecurringPayment, out message );
        }

        public static bool TryCreate(
            string name,
            string description,
            decimal amount,
            string partyName,
            int paymentDay,
            PaymentDirection direction,
            int paymentIntervalMonths,
            out RecurringPayment? RecurringPayment,
            out string message )
        {
            RecurringPayment = null;
            if (
                  !TryValidateName( name, out string validName, out message )
                || !TryValidateAmount( amount, out decimal validAmount, out message )
                || !TryValidatePartyName( partyName, out string validPartyName, out message )
                || !TryValidatePaymentDay( paymentDay, out int validPaymentDay, out message )
                || !TryValidateIntervalMonths( paymentIntervalMonths, out int validPaymentIntervalMonths, out message ) )
                return false;

            RecurringPayment newRecurringPayment = new( validName, description?.Trim() ?? "", validAmount, validPartyName, validPaymentDay, direction, validPaymentIntervalMonths);

            RecurringPayment = newRecurringPayment;

            message = "All values are valid. RecurringPayment created.";

            return true;

        }

        public bool TryChangeName( string newName, out string message )
        {
            if ( !TryValidateName( newName, out string validName, out message ) )
                return false;

            _name = validName;
            message = "Successfully changed RecurringPayment name.";
            return true;
        }
        private static bool TryValidateName( string newName, out string validName, out string message )
        {
            if ( string.IsNullOrWhiteSpace( newName ) )
            {
                validName = string.Empty;
                message = "RecurringPayment name cannot be empty.";
                return false;
            }

            validName = newName.Trim( );
            message = "RecurringPayment name is valid";
            return true;
        }

        public bool TryChangePartyName( string newPartyName, out string message )
        {
            if ( !TryValidatePartyName( newPartyName, out string validPartyName, out message ) )
                return false;

            _partyName = validPartyName;
            message = "Successfully changed PartyName name.";
            return true;
        }
        private static bool TryValidatePartyName( string newPartyName, out string validPartyName, out string message )
        {
            if ( string.IsNullOrWhiteSpace( newPartyName ) )
            {
                validPartyName = string.Empty;
                message = "PartyName name cannot be empty.";
                return false;
            }

            validPartyName = newPartyName.Trim( );
            message = "PartyName name is valid";
            return true;
        }
        public bool TryChangeAmount( decimal newAmount, out string message )
        {
            if ( !TryValidateAmount( newAmount, out decimal validAmount, out message ) )
                return false;

            _amount = validAmount;
            message = "Succesfully changed amount.";
            return true;
        }

        private static bool TryValidateAmount( decimal newAmount, out decimal validAmount, out string message )
        {
            if ( newAmount <= 0m )
            {
                validAmount = 0m;
                message = "RecurringPayment amount is less than or equal to 0.";
                return false;
            }
            validAmount = newAmount;
            message = "RecurringPayment Amount is valid";
            return true;
        }

        public bool TryChangeDescription( string? newDescription, out string message )
        {
            _description = newDescription?.Trim( ) ?? "";

            if ( string.IsNullOrWhiteSpace( _description ) )
                message = "RecurringPayment description has been removed,";
            else
                message = "Successfully changed RecurringPayment description.";

            return true;
        }

        public bool TryChangePaymentDay( int newDay, out string message )
        {
            if ( !TryValidatePaymentDay( newDay, out int validDay, out message ) )
                return false;

            _paymentDay = validDay;
            message = "Succesfully changed payment date.";
            return true;
        }

        private static bool TryValidatePaymentDay( int newPaymentDay, out int validPaymentDay, out string message )
        {
            if ( newPaymentDay < 1 || newPaymentDay > 28 )
            {
                message = "Payment day is not valid. Enter a value between 1 and 28.";
                validPaymentDay = 0;
                return false;
            }

            validPaymentDay = newPaymentDay;
            message = "Payment Day is valid";
            return true;
        }
        public bool TryChangePaymentIntervalMonths( int newIntervalMonths, out string message )
        {
            if ( !TryValidateIntervalMonths( newIntervalMonths, out int validIntervalMonths, out message ) )
                return false;

            _paymentIntervalMonths = validIntervalMonths;
            message = "Succesfully changed payment interval.";
            return true;
        }

        private static bool TryValidateIntervalMonths( int newIntervalMonths, out int validIntervalMonths, out string message )
        {
            if ( newIntervalMonths < 1 || newIntervalMonths > 24 )
            {
                message = "Payment interval months is not valid. Enter a value between 1 and 24.";
                validIntervalMonths = 0;
                return false;
            }

            validIntervalMonths = newIntervalMonths;
            message = "Payment interval months Day is valid";
            return true;
        }
    }
}
