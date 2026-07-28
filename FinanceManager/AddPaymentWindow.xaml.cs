using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FinanceManager
{
    /// <summary>
    /// Interaction logic for AddPaymentWindow.xaml
    /// </summary>
    public partial class AddPaymentWindow : Window
    {
        public RecurringPayment? CreatedPayment { get; private set; }
        public AddPaymentWindow( )
        {
            InitializeComponent( );
        }

        private void Save_Click( object sender, RoutedEventArgs e )
        {
            if ( !decimal.TryParse( txtAmount.Text, out decimal amount ) )
            {
                MessageBox.Show( "Enter a valid amount.", "Invalid amount", MessageBoxButton.OK, MessageBoxImage.Warning );
                return;
            }

            if ( !int.TryParse( txtPaymentDay.Text, out int paymentDay ) )
            {
                MessageBox.Show( "Enter a valid payment day.", "Invalid payment day", MessageBoxButton.OK, MessageBoxImage.Warning );
                return;
            }

            if ( !int.TryParse( txtPaymentInterval.Text, out int paymentIntervalMonths ) )
            {
                MessageBox.Show( "Enter a valid payment interval.", "Invalid payment interval", MessageBoxButton.OK, MessageBoxImage.Warning );
                return;
            }

            PaymentDirection direction = cmbDirection.SelectedIndex == 0  ? PaymentDirection.Incoming : PaymentDirection.Outgoing;

            bool result = RecurringPayment.TryCreate(
                txtName.Text,
                txtDescription.Text,
                amount,
                txtPartyName.Text,
                paymentDay,
                direction,
                paymentIntervalMonths,
                out RecurringPayment? payment,
                out string message);

            if ( !result )
            {
                MessageBox.Show( message, "Invalid payment", MessageBoxButton.OK, MessageBoxImage.Warning );
                return;
            }

            CreatedPayment = payment;

            DialogResult = true;
        }

        private void Cancel_Click( object sender, RoutedEventArgs e )
        {
            DialogResult = false;
            Close( );
        }
    }
}
