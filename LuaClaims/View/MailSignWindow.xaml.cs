using LuaClaims.ViewModel;
using System.Windows;

namespace LuaClaims.View
{

    public partial class MailSignWindow : Window
    {
        public MailSignWindow(MailSignVM _mailSignVM)
        {
            InitializeComponent();
            this.DataContext = _mailSignVM;
        }
    }
}
