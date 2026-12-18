using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UP01.Shoes
{
    public partial class Product
    {
        private static readonly Brush DiscountBrush = Brushes.SeaGreen;
        private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

        public long Quantity => ProductSize.Sum(size => (long)size.Quantity);
        public string Sizes => string.Join(", ", ProductSize.OrderBy(s => s.ShoeSize)
            .Select(s => $"{s.ShoeSize} ({s.Quantity} шт.)"));
        public decimal FinalPrice => Price - Price * Discount / 100m;
        public bool LargeDiscount => Discount > 15;
        public bool OutOfStock => Quantity == 0;
        public BitmapSource DisplayPhoto => PhotoFiles.Load(Photo);
        public string Heading => $"{Category.Name} | {Name}  ·  {Article}";
        public string Details => $"{Description}\nПроизводитель: {Manufacturer.Name}\nПоставщик: {Supplier.Name}"
            + $"\nРазмеры: {Sizes}\nЕдиница измерения: {UnitOfMeasurement}\nНа складе: {Quantity}";
        public string DiscountText => $"Скидка: {Discount}%";
        public string PriceText => Price.ToString("N2", Russian) + " ₽";
        public string FinalPriceText => Discount > 0 ? FinalPrice.ToString("N2", Russian) + " ₽" : "";
        public Brush PriceColor => Discount > 0 ? Brushes.Red : Brushes.Black;
        public TextDecorationCollection PriceDecoration => Discount > 0 ? TextDecorations.Strikethrough : null;
        public Brush RowColor => OutOfStock ? Brushes.LightBlue : LargeDiscount ? DiscountBrush : Brushes.White;

        internal bool Matches(string[] words)
        {
            var fields = new[]
            {
                Article, Name, Category.Name, Description, Manufacturer.Name, Supplier.Name, UnitOfMeasurement, SizeRange, Sizes, Photo
            };
            return words.All(word => fields.Any(field =>
                field != null && field.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0));
        }
    }
}
