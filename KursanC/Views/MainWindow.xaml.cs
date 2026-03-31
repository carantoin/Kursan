using System.Windows;
using Kursan.ViewModels;

namespace Kursan.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(string token)
        {
            InitializeComponent();
            DataContext = new NavigationViewModel(token);
        }
    }
}