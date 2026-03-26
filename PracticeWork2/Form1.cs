namespace PracticeWork2_
{
    public partial class Form1 : Form
    {
        // Умовні ціни на бензин
        private const decimal Price92 = 45.0m;
        private const decimal Price95 = 50.0m;
        private const decimal Price98 = 55.0m;

        // Умовні ціни на товари
        private const decimal PriceCoffee = 30.0m;
        private const decimal PriceHotdog = 50.0m;
        public Form1()
        {
            InitializeComponent();
            this.Text = "PracticeWork2 - Автозаправка";

            // Налаштування ComboBox за замовчуванням при запуску
            if (comboBoxPetrol.Items.Count > 1)
                comboBoxPetrol.SelectedIndex = 1; // Вибираємо 95-й за замовчуванням

            // Прив'язка подій до кнопок (якщо ви не зробили це подвійним кліком у конструкторі)
            buttonOrder.Click += ButtonOrder_Click;
            buttonCancel.Click += ButtonCancel_Click;
            buttonExit.Click += ButtonExit_Click;
        }
        private void ButtonOrder_Click(object? sender, EventArgs e)
        {
            decimal totalCost = 0;

            // 1. Розрахунок вартості бензину
            decimal liters = numericUpDownLiters.Value;
            if (liters > 0 && comboBoxPetrol.SelectedItem != null)
            {
                decimal petrolPricePerLiter = 0;
                string selectedPetrol = comboBoxPetrol.SelectedItem?.ToString() ?? string.Empty;

                switch (selectedPetrol)
                {
                    case "92": petrolPricePerLiter = Price92; break;
                    case "95": petrolPricePerLiter = Price95; break;
                    case "98": petrolPricePerLiter = Price98; break;
                }

                decimal petrolCost = liters * petrolPricePerLiter;

                // Застосування знижки, якщо є картка (наприклад, 5%)
                if (checkBoxDiscount.Checked)
                {
                    petrolCost -= petrolCost * 0.05m;
                }

                totalCost += petrolCost;
            }

            // 2. Розрахунок вартості супутніх товарів
            if (checkBoxCoffee.Checked) totalCost += PriceCoffee;
            if (checkBoxHotdog.Checked) totalCost += PriceHotdog;

            // 3. Виведення результату
            if (totalCost == 0)
            {
                MessageBox.Show("Ви нічого не замовили.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show($"До сплати: {totalCost:F2} грн.", "Замовлення оформлено", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ButtonCancel_Click(object? sender, EventArgs e)
        {
            // Очищення NumericUpDown за завданням
            numericUpDownLiters.Value = numericUpDownLiters.Minimum;

            // Додатково: логічно буде також скинути інші чекбокси для повного скасування
            checkBoxDiscount.Checked = false;
            checkBoxCoffee.Checked = false;
            checkBoxHotdog.Checked = false;
        }

        private void ButtonExit_Click(object? sender, EventArgs e)
        {
            // Закриття форми
            this.Close();
        }
    }
}
