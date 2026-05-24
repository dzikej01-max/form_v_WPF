using System.Text;
using System.Windows;

namespace OrderCalculator
{
	public partial class DetailsWindow : Window
	{
		public DetailsWindow(bool pizza, bool burger, bool coffee)
		{
			InitializeComponent();
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("Выбранные позиции:");
			if (pizza) sb.AppendLine("• Пицца Маргарита - 350 руб.");
			if (burger) sb.AppendLine("• Бургер Классический - 200 руб.");
			if (coffee) sb.AppendLine("• Капучино - 120 руб.");
			if (!pizza && !burger && !coffee)
				sb.AppendLine("Ничего не выбрано");
			DetailsList.Text = sb.ToString();
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			Close();
		}
	}
}