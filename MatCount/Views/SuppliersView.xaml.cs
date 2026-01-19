using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;

namespace MatCount.Views
{
    public partial class SuppliersView : UserControl
    {
        public SuppliersView()
        {
            InitializeComponent();
        }
        private void NamePreviewInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"[^а-яА-ЯёЁ\s\-\""«»]");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void Name_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox && !string.IsNullOrEmpty(textBox.Text))
            {
                if (char.IsLower(textBox.Text[0]))
                {
                    int caretIndex = textBox.CaretIndex;
                    textBox.TextChanged -= Name_TextChanged;

                    textBox.Text = char.ToUpper(textBox.Text[0]) + textBox.Text.Substring(1);

                    textBox.CaretIndex = caretIndex;
                    textBox.TextChanged += Name_TextChanged;
                }
            }
        }

        private void NumberPreviewInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Phone_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.TextChanged -= Phone_TextChanged;

                string text = textBox.Text;
                string digits = new string(text.Where(char.IsDigit).ToArray());

                if (string.IsNullOrEmpty(digits))
                {
                    textBox.Text = "";
                }
                else
                {
                    if (digits.StartsWith("7") || digits.StartsWith("8"))
                    {
                        if (digits.Length > 1) digits = digits.Substring(1);
                        else digits = "";
                    }

                    if (digits.Length > 10) digits = digits.Substring(0, 10);

                    string formatted = "+7(";
                    if (digits.Length > 0) formatted += digits.Substring(0, System.Math.Min(3, digits.Length));
                    if (digits.Length >= 3) formatted += ")";
                    if (digits.Length > 3) formatted += digits.Substring(3, System.Math.Min(7, digits.Length - 3));

                    textBox.Text = formatted;
                    textBox.CaretIndex = textBox.Text.Length;
                }

                textBox.TextChanged += Phone_TextChanged;
            }
        }

        private void PhonePreviewInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}