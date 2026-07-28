using System.Globalization;
using System.Windows;

namespace FinanceManager
{
    public partial class MainWindow : Window
    {
        // This is the single Budget used throughout this window.
        private readonly Budget _globalBudget = new();

        public MainWindow( )
        {
            InitializeComponent( );

            // Display the initial £0.00 values.
            RefreshBudgetDisplay( );
        }

        private void AddPayment_Click(
            object sender,
            RoutedEventArgs e )
        {
            AddPaymentWindow addPaymentWindow = new()
            {
                Owner = this
            };

            bool? result = addPaymentWindow.ShowDialog();

            // Stop if the user cancelled or closed the window.
            if ( result != true )
                return;

            // A successful save should produce a payment,
            // but we still protect against null.
            if ( addPaymentWindow.CreatedPayment is null )
                return;

            bool added = _globalBudget.TryAddPayment(
                addPaymentWindow.CreatedPayment,
                out string message);

            if ( !added )
            {
                MessageBox.Show(
                    message,
                    "Unable to add payment",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning );

                return;
            }

            // This must happen after the payment is added.
            RefreshBudgetDisplay( );

            MessageBox.Show(
                message,
                "Payment added",
                MessageBoxButton.OK,
                MessageBoxImage.Information );
        }

        private void RefreshBudgetDisplay( )
        {
            CultureInfo ukCulture =
                CultureInfo.GetCultureInfo("en-GB");

            txtBudgetLeftAmount.Text =
                _globalBudget.MonthlyRemaining.ToString(
                    "C2",
                    ukCulture );

            txtIncomingAmount.Text =
                _globalBudget.MonthlyIncomingTotal.ToString(
                    "C2",
                    ukCulture );

            txtOutgoingAmount.Text =
                _globalBudget.MonthlyOutgoingTotal.ToString(
                    "C2",
                    ukCulture );

            // Force the DataGrid to reload the collection.
            dgvRecurringPayments.ItemsSource = null;
            dgvRecurringPayments.ItemsSource =
                _globalBudget.RecurringPayments;
        }
    }
}