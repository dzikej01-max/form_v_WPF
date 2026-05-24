using System.Windows;

namespace OrderCalculator
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void OrderButton_Click(object sender, RoutedEventArgs e)
		{
			string customerName = NameTextBox.Text.Trim();

			if (string.IsNullOrEmpty(customerName))
			{
				MessageBox.Show("Введите имя клиента!", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			OrderWindow orderWindow = new OrderWindow(customerName);
			bool? result = orderWindow.ShowDialog();

			if (result == true)
			{
				int sum = orderWindow.TotalSum;
				ResultLabel.Text = $"Сумма заказа: {sum} руб.";

				// ДОБАВЛЯЕМ В ИСТОРИЮ
				HistoryListBox.Items.Add($"{customerName} — {sum} руб.");
				NameTextBox.Text = "";
			}
			else
			{
				ResultLabel.Text = "Заказ отменён.";
			}
		}
	}
}