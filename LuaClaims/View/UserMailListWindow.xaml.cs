using LuaClaims.ViewModel;
using System.Windows;

namespace LuaClaims.View
{

    public partial class UserMailListWindow : Window
    {
        public UserMailListWindow(UserMailListVM viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }
    }
}
