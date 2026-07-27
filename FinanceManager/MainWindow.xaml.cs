using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FinanceManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            PaymentDirection direction = PaymentDirection.Incoming;

            if (RecurringPayment.TryCreate("Salary", "Monthly salary", 7500m, "Teledyne", 31, direction, 1, out RecurringPayment recPayment, out string message))
            {
                MessageBox.Show(message);
            }
            else
            {
                MessageBox.Show(message);
            }
        }
    }
}