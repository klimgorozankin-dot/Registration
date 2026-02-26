using Avalonia.Controls;
using Avalonia.Interactivity;

namespace _1111111111.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var button = this.FindControl<Button>("SendText");
            if (button != null)
            {
                button.Click += OnSendTextClick;
            }
        }

        private void OnSendTextClick(object sender, RoutedEventArgs e)
        {
            var InputName = this.FindControl<TextBox>("InputName");
            var GreetingText = this.FindControl<TextBlock>("GreetingText");
            var InputAge = this.FindControl<TextBlock>("InputAge");
            var Inputdata = this.FindControl<TextBlock>("Inputdata");


            if (InputName != null && GreetingText != null)
            {
                string name = InputName.Text;
                string name1 = InputAge.Text;
                string name2 = Inputdata.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    GreetingText.Text = "Вы не ввели ФИО!";
                }
                else
                {
                    GreetingText.Text = $"Здравствуйте, {name}";
                }
                if (string.IsNullOrWhiteSpace(name1))
                {
                    GreetingText.Text = "Вы не ввели возраст!";
                }
                else
                {
                    GreetingText.Text = $"Здравствуйте, {name}";
                }
                if (string.IsNullOrWhiteSpace(name2))
                {
                    GreetingText.Text = "Вы не ввели дата рождения!";
                }
                else
                {
                    GreetingText.Text = $"Здравствуйте, {name}";
                }
            }
        }
    }
}