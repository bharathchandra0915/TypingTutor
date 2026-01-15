using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using TypingTutor.ViewModels;

namespace TypingTutor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new TypingTestViewModel();
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (DataContext is TypingTestViewModel vm)
            {
                vm.KeyPressedCommand.Execute(e.Key);
            }

            e.Handled = true;
        }

        private void TextBox_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(sender as UIElement);
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(InputBox);
        }
    }
}