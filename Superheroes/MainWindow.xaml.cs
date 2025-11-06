using System.Windows;
using Superheroes.ViewModels;

namespace Superheroes
{
    public partial class MainWindow : Window
    {
        private MainWindowViewModel vm => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void NextHero_Click(object sender, RoutedEventArgs e)
        {
            vm.NextHero();
        }

        private void PrevHero_Click(object sender, RoutedEventArgs e)
        {
            vm.PrevHero();
        }
    }
}
