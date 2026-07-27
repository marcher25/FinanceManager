using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceManager
{
    public class Bill
    {
        private string     _name;
        private string     _description;
        private decimal    _amount;
        private string     _vendor;
        private int        _paymentDay;
        private int        _paymentIntervalMonths;

        private Bill( string name, string description, decimal amount, string vendor, int paymentDay, int paymentIntervalMonths = 1 )
        {
            _name = name;
            _description = description;
            _amount = amount;
            _vendor = vendor;
            _paymentDay = paymentDay;
            _paymentIntervalMonths = paymentIntervalMonths;
        }

        public string Name => _name;
        public string Description => _description;
        public decimal Amount => _amount;
        public string Vendor => _vendor;
        public int PaymentDay => _paymentDay;
        public int PaymentIntervalMonths => _paymentIntervalMonths;

        public static bool TryCreate( string name, string description, decimal amount, string vendor, int paymentDay, out Bill? bill, out string message )
        {
            return TryCreate( name, description, amount, vendor, paymentDay, 1, out bill, out message );
        }

        public static bool TryCreate(
            string name,
            string description,
            decimal amount,
            string vendor,
            int paymentDay,
            int paymentIntervalMonths,
            out Bill? bill,
            out string message )
        {
            bill = null;
            if (
                  !TryValidateName( name, out string validName, out message )
                || !TryValidateAmount( amount, out decimal validAmount, out message )
                || !TryValidateVendor( vendor, out string validVendor, out message )
                || !TryValidatePaymentDay( paymentDay, out int validPaymentDay, out message )
                || !TryValidateIntervalMonths( paymentIntervalMonths, out int validPaymentIntervalMonths, out message ) )
                return false;

            Bill newBill = new Bill(validName, description?.Trim() ?? "", validAmount, validVendor, validPaymentDay, validPaymentIntervalMonths);

            bill = newBill;

            message = "All values are valid. Bill created.";

            return true;

        }

        public bool TryChangeName( string newName, out string message )
        {
            if ( !TryValidateName( newName, out string validName, out message ) )
                return false;

            _name = validName;
            message = "Succesfully changed bill name.";
            return true;
        }
        private static bool TryValidateName( string newName, out string validName, out string message )
        {
            if ( string.IsNullOrWhiteSpace( newName ) )
            {
                validName = string.Empty;
                message = "Bill name cannot be empty.";
                return false;
            }

            validName = newName.Trim( );
            message = "Bill name is valid";
            return true;
        }

        public bool TryChangeVendor( string newVendor, out string message )
        {
            if ( !TryValidateVendor( newVendor, out string validVendor, out message ) )
                return false;

            _vendor = validVendor;
            message = "Successfully changed vendor name.";
            return true;
        }
        private static bool TryValidateVendor( string newVendor, out string validVendor, out string message )
        {
            if ( string.IsNullOrWhiteSpace( newVendor ) )
            {
                validVendor = string.Empty;
                message = "Vendor name cannot be empty.";
                return false;
            }

            validVendor = newVendor.Trim( );
            message = "Vendor name is valid";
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
                message = "Bill amount is less than or equal to 0.";
                return false;
            }
            validAmount = newAmount;
            message = "Bill Amount is valid";
            return true;
        }

        public bool TryChangeDescription( string? newDescription, out string message )
        {
            _description = newDescription?.Trim( ) ?? "";

            if ( string.IsNullOrWhiteSpace( _description ) )
                message = "Bill description has been removed,";
            else
                message = "Successfully changed Bill description.";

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
