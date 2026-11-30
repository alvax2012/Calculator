using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        // Поля для хранения состояния калькулятора
        private double currentValue;      // Текущее введённое число
        private double previousValue;     // Предыдущее число (до операции)
        private string currentOperation;  // Текущая операция (+, -, *, /)
        private bool isNewNumber;         // Флаг: начинается ли ввод нового числа
        private List<string> history;     // Список для хранения истории операций

        public Form1()
        {
            InitializeComponent();
            InitializeCalculator();

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn && int.TryParse(btn.Text, out _))
                {
                    btn.Click += NumberButton_Click;
                }
            }
            btnSign.Click += btnSign_Click;
            btnDot.Click += btnDot_Click;
            btnAdd.Click += OperationButton_Click;
            btnSubtract.Click += OperationButton_Click;
            btnMultiply.Click += OperationButton_Click;
            btnDivide.Click += OperationButton_Click;
            btnEquals.Click += btnEquals_Click;
            btnHistory.Click += btnHistory_Click;
        }

        private void InitializeCalculator()
        {
            currentValue = 0;
            previousValue = 0;
            currentOperation = "";
            isNewNumber = true;
            history = new List<string>();
            textBoxDisplay.Text = "0";
        }

        // ========== ОБРАБОТЧИКИ КНОПОК ЦИФР ==========
        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string digit = btn.Text;

            if (isNewNumber)
            {
                textBoxDisplay.Text = digit;
                isNewNumber = false;
            }
            else
            {
                // Не даём вводить несколько нулей в начале
                if (textBoxDisplay.Text == "0" && digit != "0")
                    textBoxDisplay.Text = digit;
                else if (textBoxDisplay.Text != "0")
                    textBoxDisplay.Text += digit;
            }
        }

        // Кнопка "0" — отдельная обработка
        private void btnZero_Click(object sender, EventArgs e)
        {
            if (isNewNumber)
            {
                textBoxDisplay.Text = "0";
                isNewNumber = false;
            }
            else if (textBoxDisplay.Text != "0")
            {
                textBoxDisplay.Text += "0";
            }
        }

        // ========== КНОПКА ДЕСЯТИЧНОЙ ЗАПЯТОЙ ==========
        private void btnDot_Click(object sender, EventArgs e)
        {
            if (isNewNumber)
            {
                textBoxDisplay.Text = "0,";
                isNewNumber = false;
            }
            else if (!textBoxDisplay.Text.Contains(","))
            {
                textBoxDisplay.Text += ",";
            }
        }

        // ========== КНОПКИ АРИФМЕТИЧЕСКИХ ОПЕРАЦИЙ ==========
        private void OperationButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Считываем текущее значение с дисплея
            if (!TryParseDisplay(out currentValue))
            {
                ShowError("Некорректное число");
                return;
            }

            // Если уже была предыдущая операция И мы не начали вводить новое число
            // то вычисляем промежуточный результат (цепочка: 2+3+4)
            if (!string.IsNullOrEmpty(currentOperation) && !isNewNumber)
            {
                CalculateResult();
            }
            else
            {
                // Первый раз нажали операцию — просто сохраняем значение
                previousValue = currentValue;
            }

            
            currentOperation = btn.Text;
            isNewNumber = true;
        }

        // Кнопка "±"
        private void btnSign_Click(object sender, EventArgs e)
        {
            // Начало ввода: готовим ввод отрицательного числа
            if (textBoxDisplay.Text == "0")
            {
                textBoxDisplay.Text = "-0";
                isNewNumber = false;   // цифры будут заменять ноль, сохраняя минус
                return;
            }

            ToggleSign();
        }

        // ========== КНОПКА "=" ==========
        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentOperation)) return;

            if (!TryParseDisplay(out currentValue))
            {
                ShowError("Некорректное число");
                return;
            }

            CalculateResult();
            currentOperation = "";
            isNewNumber = true;
        }

        // ========== ОСНОВНОЙ МЕТОД ВЫЧИСЛЕНИЯ ==========
        private void CalculateResult()
        {
            double result = 0;
            string expression = $"{FormatNumber(previousValue)} {currentOperation} {FormatNumber(currentValue)}";

            try
            {
                switch (currentOperation)
                {
                    case "+":
                        result = previousValue + currentValue;
                        break;
                    case "-":
                        result = previousValue - currentValue;
                        break;
                    case "x":
                        result = previousValue * currentValue;
                        break;
                    case "/":
                        // Обработка деления на ноль
                        if (currentValue == 0)
                        {
                            ShowError("Деление на ноль!");
                            return;
                        }
                        result = previousValue / currentValue;
                        break;
                }

                // Записываем операцию в историю
                string historyEntry = $"{expression} = {FormatNumber(result)}";
                history.Add(historyEntry);
                if (history.Count > 20) history.RemoveAt(0); // Храним не более 20 записей

                // Выводим результат
                textBoxDisplay.Text = FormatNumber(result);
                previousValue = result;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка вычисления");
            }
        }

        // ========== КНОПКА "ОЧИСТИТЬ" ==========
        private void btnClear_Click(object sender, EventArgs e)
        {
            InitializeCalculator();
        }

        // ========== КНОПКА "ИСТОРИЯ" ==========
        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (history.Count == 0)
            {
                MessageBox.Show("История пуста.", "История",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string historyText = string.Join(Environment.NewLine, history);

            // Создаём отдельное окно для отображения истории
            Form historyForm = new Form
            {
                Text = "История вычислений",
                Size = new System.Drawing.Size(350, 400),
                StartPosition = FormStartPosition.CenterParent
            };

            ListBox listBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new System.Drawing.Font("Consolas", 10)
            };
            listBox.Items.AddRange(history.ToArray());

            Button clearHistoryBtn = new Button
            {
                Text = "Очистить историю",
                Dock = DockStyle.Bottom,
                Height = 30
            };
            clearHistoryBtn.Click += (s, ev) =>
            {
                history.Clear();
                historyForm.Close();
            };

            historyForm.Controls.Add(listBox);
            historyForm.Controls.Add(clearHistoryBtn);
            historyForm.ShowDialog();
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        // Безопасное преобразование текста дисплея в число
        private bool TryParseDisplay(out double value)
        {
            // Поддерживаем и запятую, и точку как разделитель
            string text = textBoxDisplay.Text.Replace(".", ",");
            return double.TryParse(text, NumberStyles.Any,
                CultureInfo.GetCultureInfo("ru-RU"), out value);
        }

        // Форматирование числа: убираем лишние нули (1.50 → 1,5)
        private string FormatNumber(double number)
        {
            return number.ToString("G", CultureInfo.GetCultureInfo("ru-RU"));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Вывод сообщения об ошибке
        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            InitializeCalculator();
        }

        // Вспомогательный метод: меняет знак текста на дисплее
        private void ToggleSign()
        {
            string text = textBoxDisplay.Text;
            
            textBoxDisplay.Text = text.StartsWith("-") ? text.Substring(1) : "-" + text;

            
        }


    }
}