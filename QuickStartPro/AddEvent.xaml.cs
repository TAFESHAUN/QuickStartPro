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

namespace QuickStartPro
{
    /// <summary>
    /// Interaction logic for AddEvent.xaml
    /// </summary>
    public partial class AddEvent : Window
    {
        public AddEvent()
        {
            InitializeComponent();
        }

        private void Confirm_New_Event(object sender, RoutedEventArgs e)
        {
            // TODO: Add logic to save event to file path for CSV chosen
            // TODO: Add logic to close this window and return to main window 
            
            
            // OPTIONAL: WHEN I save make sure save happens before close
                    // - Async to make save before close wait to close
        }
    }
}
