using System;
using System.Windows.Controls;

namespace lab9
{
    internal class Input
    {
        // Метод для проверки и получения часов из TextBox
        public static bool TryGetHours(TextBox textBox, out byte hours, out string errorMessage)
        {
            hours = 0;
            errorMessage = "";

            try
            {
                string input = textBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    errorMessage = "Поле не может быть пустым";
                    return false;
                }

                if (!byte.TryParse(input, out hours))
                {
                    errorMessage = "Введите целое число";
                    return false;
                }

                if (hours < 0 || hours > 23)
                {
                    errorMessage = "Часы должны быть от 0 до 23";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Ошибка: {ex.Message}";
                return false;
            }
        }

        // Метод для проверки и получения минут из TextBox
        public static bool TryGetMinutes(TextBox textBox, out byte minutes, out string errorMessage)
        {
            minutes = 0;
            errorMessage = "";

            try
            {
                string input = textBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    errorMessage = "Поле не может быть пустым";
                    return false;
                }

                if (!byte.TryParse(input, out minutes))
                {
                    errorMessage = "Введите целое число";
                    return false;
                }

                if (minutes < 0 || minutes > 59)
                {
                    errorMessage = "Минуты должны быть от 0 до 59";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Ошибка: {ex.Message}";
                return false;
            }
        }

        // Метод для одновременной проверки часов и минут
        public static bool TryGetTime(TextBox hoursBox, TextBox minutesBox,
                                      out byte hours, out byte minutes,
                                      out string errorMessage)
        {
            hours = 0;
            minutes = 0;

            if (!TryGetHours(hoursBox, out hours, out errorMessage))
                return false;

            if (!TryGetMinutes(minutesBox, out minutes, out errorMessage))
                return false;

            errorMessage = "";
            return true;
        }
    }
}