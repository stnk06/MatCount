using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace MatCount.Helpers
{
    public static class TextBlockHighlighter
    {
        // 1. Текст поиска (что ищем)
        public static readonly DependencyProperty SelectionProperty =
            DependencyProperty.RegisterAttached(
                "Selection",
                typeof(string),
                typeof(TextBlockHighlighter),
                new PropertyMetadata(string.Empty, OnPropertyChanged));

        public static string GetSelection(DependencyObject obj) => (string)obj.GetValue(SelectionProperty);
        public static void SetSelection(DependencyObject obj, string value) => obj.SetValue(SelectionProperty, value);

        // 2. Исходный текст (где ищем) - ВАЖНО для DataGrid
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.RegisterAttached(
                "Text",
                typeof(string),
                typeof(TextBlockHighlighter),
                new PropertyMetadata(string.Empty, OnPropertyChanged));

        public static string GetText(DependencyObject obj) => (string)obj.GetValue(TextProperty);
        public static void SetText(DependencyObject obj, string value) => obj.SetValue(TextProperty, value);

        // 3. Цвет подсветки
        public static readonly DependencyProperty HighlightBrushProperty =
            DependencyProperty.RegisterAttached(
                "HighlightBrush",
                typeof(Brush),
                typeof(TextBlockHighlighter),
                new PropertyMetadata(Brushes.Yellow)); // Желтый по умолчанию

        public static Brush GetHighlightBrush(DependencyObject obj) => (Brush)obj.GetValue(HighlightBrushProperty);
        public static void SetHighlightBrush(DependencyObject obj, Brush value) => obj.SetValue(HighlightBrushProperty, value);

        // Обработчик изменений
        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBlock textBlock)
            {
                HighlightText(textBlock);
            }
        }

        private static void HighlightText(TextBlock textBlock)
        {
            string text = GetText(textBlock); // Берем текст из нашего свойства
            string highlight = GetSelection(textBlock);
            Brush highlightBrush = GetHighlightBrush(textBlock);

            textBlock.Inlines.Clear();

            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            if (string.IsNullOrEmpty(highlight))
            {
                textBlock.Inlines.Add(new Run(text));
                return;
            }

            int index = text.IndexOf(highlight, StringComparison.CurrentCultureIgnoreCase);
            if (index < 0)
            {
                textBlock.Inlines.Add(new Run(text));
                return;
            }

            int lastIndex = 0;
            while (index >= 0)
            {
                // До совпадения
                if (index > lastIndex)
                {
                    textBlock.Inlines.Add(new Run(text.Substring(lastIndex, index - lastIndex)));
                }

                // Совпадение
                var highlightRun = new Run(text.Substring(index, highlight.Length))
                {
                    Background = highlightBrush,
                    FontWeight = FontWeights.Bold
                };
                textBlock.Inlines.Add(highlightRun);

                lastIndex = index + highlight.Length;
                index = text.IndexOf(highlight, lastIndex, StringComparison.CurrentCultureIgnoreCase);
            }

            // Остаток
            if (lastIndex < text.Length)
            {
                textBlock.Inlines.Add(new Run(text.Substring(lastIndex)));
            }
        }
    }
}