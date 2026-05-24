using System.Windows
;
namespace OrderCalculator
{
	public partial class OrderWindow : Window
	{
		public int TotalSum { get; private set; }
		public OrderWindow(string customerName)
		{
			InitializeComponent();
			WelcomeLabel.Text = $"Здравствуйте, {customerName}! Выберите блюда:";
		}
		private void ConfirmButton_Click(object sender, RoutedEventArgs e)
		{
			int sum = 0;
			if (PizzaCheck.IsChecked == true) sum += 350;
			if (BurgerCheck.IsChecked == true) sum += 200;
			if (CoffeeCheck.IsChecked == true) sum += 120;
			if (sum == 0)
			{
				MessageBox.Show
("Выберите хотя бы одну позицию!", "Внимание",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			TotalSum = sum;
			DialogResult = true;
			Close();
		}
		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
		private void DetailsButton_Click(object sender, RoutedEventArgs e)
		{
			DetailsWindow detailsWindow = new DetailsWindow(
				PizzaCheck.IsChecked == true,
				BurgerCheck.IsChecked == true,
				CoffeeCheck.IsChecked == true
			);
			detailsWindow.Show
();
		}
	}
}

