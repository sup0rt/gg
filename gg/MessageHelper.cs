using System.Windows;

namespace gg
{
    static class MessageHelper
    {
        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void ShowError(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        public static MessageBoxResult ShowWarning(string text)
        {
            return MessageBox.Show(text, "Подтверждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
        }
    }
}
