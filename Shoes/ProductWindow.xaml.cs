using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace UP01.Shoes
{
    internal partial class ProductWindow : Window
    {
        private readonly int? productId;
        private BitmapSource newPhoto;
        private bool removePhoto;
        private readonly ObservableCollection<SizeRow> sizes = new ObservableCollection<SizeRow>();

        public class SizeRow
        {
            public string Size { get; set; }
            public string Count { get; set; }
        }

        internal ProductWindow(int? id)
        {
            InitializeComponent();
            productId = id;
            Title = id.HasValue ? "Редактирование товара" : "Добавление товара";
            DeleteButton.Visibility = id.HasValue ? Visibility.Visible : Visibility.Collapsed;
            ProductId.Visibility = DeleteButton.Visibility;

            using (var context = Core.Open())
            {
                CategoryBox.ItemsSource = context.Category.AsNoTracking().OrderBy(item => item.Name).ToList();
                ManufacturerBox.ItemsSource = context.Manufacturer.AsNoTracking().OrderBy(item => item.Name).ToList();
                SupplierBox.ItemsSource = context.Supplier.AsNoTracking().OrderBy(item => item.Name).ToList();
                var product = id.HasValue ? context.Product.Find(id.Value) : new Product();
                if (product == null)
                {
                    throw new InvalidOperationException("Товар уже удалён.");
                }

                ProductId.Text = $"ID: {product.ID}";
                ArticleBox.Text = product.Article ?? "";
                ProductNameBox.Text = product.Name ?? "";
                DescriptionBox.Text = product.Description ?? "";
                CategoryBox.SelectedValue = product.CategoryID;
                ManufacturerBox.SelectedValue = product.ManufacturerID;
                SupplierBox.SelectedValue = product.SupplierID;
                UnitBox.Text = product.UnitOfMeasurement ?? "шт.";
                PriceBox.Text = product.Price.ToString("0.00", CultureInfo.GetCultureInfo("ru-RU"));
                RangeBox.Text = product.SizeRange;
                foreach (var row in context.ProductSize.Where(s => s.ProductID == product.ID).OrderBy(s => s.ShoeSize))
                {
                    sizes.Add(new SizeRow { Size = row.ShoeSize.ToString(), Count = row.Quantity.ToString() });
                }
                SizeGrid.ItemsSource = sizes;
                DiscountBox.Text = product.Discount.ToString(CultureInfo.InvariantCulture);
                PhotoPreview.Source = PhotoFiles.Load(product.Photo);
            }
        }

        private void ChoosePhoto(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выбор фотографии товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png",
                CheckFileExists = true
            };
            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                var image = PhotoFiles.ReadForUpload(dialog.FileName);
                newPhoto = image;
                removePhoto = false;
                PhotoPreview.Source = image;
            }
            catch (Exception exception) when (exception is IOException || exception is NotSupportedException
                || exception is UnauthorizedAccessException || exception is FormatException)
            {
                Trace.TraceWarning("{0}", exception);
                ShowError("Выберите доступный файл JPEG или PNG, который открывается как изображение.");
            }
        }

        private void RemovePhoto(object sender, RoutedEventArgs e)
        {
            newPhoto = null;
            removePhoto = true;
            PhotoPreview.Source = PhotoFiles.Load(null);
        }

        private void SaveProduct(object sender, RoutedEventArgs e)
        {
            var article = ArticleBox.Text.Trim();
            var name = ProductNameBox.Text.Trim();
            var description = DescriptionBox.Text.Trim();
            var unit = UnitBox.Text.Trim();
            if (article.Length == 0 || name.Length == 0 || description.Length == 0 || unit.Length == 0)
            {
                ShowError("Заполните артикул, наименование, описание и единицу измерения.");
                return;
            }
            if (!(CategoryBox.SelectedValue is int categoryId) || !(ManufacturerBox.SelectedValue is int manufacturerId)
                || !(SupplierBox.SelectedValue is int supplierId))
            {
                ShowError("Выберите категорию, производителя и поставщика.");
                return;
            }
            if (!decimal.TryParse(PriceBox.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var price) || price >= 10000000000000000m || decimal.Round(price, 2) != price)
            {
                ShowError("Введите неотрицательную цену с точностью до двух знаков после запятой.");
                return;
            }
            if (!int.TryParse(DiscountBox.Text, out var discount) || discount < 0 || discount > 100)
            {
                ShowError("Введите целую скидку от 0 до 100 %.");
                return;
            }

            var range = RangeBox.Text.Split('-');
            if (range.Length != 2 || !int.TryParse(range[0], out int min) || !int.TryParse(range[1], out int max)
                || min <= 0 || max < min || sizes.Count == 0)
            {
                ShowError("Укажите размерный ряд, например 36-41, и добавьте хотя бы один размер с остатком.");
                return;
            }
            var stock = new Dictionary<int, int>();
            foreach (var row in sizes)
            {
                if (!int.TryParse(row.Size, out int size) || size < min || size > max || stock.ContainsKey(size)
                    || !int.TryParse(row.Count, out int count) || count < 0)
                {
                    ShowError("Размеры должны быть в указанном диапазоне и не повторяться. Количество — целое число от нуля.");
                    return;
                }
                stock.Add(size, count);
            }

            string savedPhoto = null;
            try
            {
                using (var context = Core.Open())
                {
                    if (context.Product.Any(item => item.Article == article && item.ID != (productId ?? 0)))
                    {
                        ShowError("Этот артикул уже есть в каталоге. Укажите другой.");
                        return;
                    }

                    var product = productId.HasValue ? context.Product.Find(productId.Value) : context.Product.Add(new Product());
                    if (product == null)
                    {
                        ShowError("Товар уже удалён. Вернитесь в каталог и обновите список.");
                        return;
                    }

                    var oldPhoto = product.Photo;
                    var photoIsShared = oldPhoto != null
                        && context.Product.Any(item => item.ID != product.ID && item.Photo == oldPhoto);
                    product.Article = article;
                    product.Name = name;
                    product.Description = description;
                    product.UnitOfMeasurement = unit;
                    product.CategoryID = categoryId;
                    product.ManufacturerID = manufacturerId;
                    product.SupplierID = supplierId;
                    product.Price = price;
                    product.SizeRange = $"{min}-{max}";
                    // Изменяем существующие остатки, а новые размеры добавляем отдельно.
                    foreach (var row in context.ProductSize.Where(s => s.ProductID == product.ID).ToList())
                    {
                        if (stock.TryGetValue(row.ShoeSize, out int count))
                        {
                            row.Quantity = count;
                            stock.Remove(row.ShoeSize);
                        }
                        else
                        {
                            context.ProductSize.Remove(row);
                        }
                    }
                    foreach (var pair in stock)
                    {
                        product.ProductSize.Add(new ProductSize { ShoeSize = pair.Key, Quantity = pair.Value });
                    }
                    product.Discount = discount;
                    if (newPhoto != null)
                    {
                        savedPhoto = PhotoFiles.Save(newPhoto);
                        product.Photo = savedPhoto;
                    }
                    else if (removePhoto)
                    {
                        product.Photo = null;
                    }

                    context.SaveChanges();
                    if ((removePhoto || savedPhoto != null) && !photoIsShared)
                    {
                        // Файл старого фото остаётся доступен до успешной записи в БД.
                        PhotoFiles.TryDelete(oldPhoto);
                    }
                }
            }
            catch (Exception exception) when (exception is EntityException || exception is DbUpdateException
                || exception is IOException || exception is UnauthorizedAccessException || exception is InvalidOperationException)
            {
                PhotoFiles.TryDelete(savedPhoto);
                Trace.TraceError("{0}", exception);
                ShowError("Изменения не сохранены. Проверьте подключение к базе, артикул и доступ к папке изображений.");
                return;
            }

            DialogResult = true;
        }

        private void DeleteProduct(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = Core.Open())
                {
                    var product = context.Product.Find(productId.Value);
                    if (product == null)
                    {
                        ShowError("Товар уже удалён. Вернитесь в каталог.");
                        return;
                    }
                    if (context.OrderProduct.Any(line => line.ProductID == product.ID))
                    {
                        ShowError("Этот товар входит в заказ. Удаление невозможно.");
                        return;
                    }
                    if (MessageBox.Show(this, "Удалить товар из каталога? Действие необратимо.", "Удаление товара",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    var oldPhoto = product.Photo;
                    var photoIsShared = oldPhoto != null
                        && context.Product.Any(item => item.ID != product.ID && item.Photo == oldPhoto);
                    context.Product.Remove(product);
                    context.SaveChanges();
                    if (!photoIsShared)
                    {
                        PhotoFiles.TryDelete(oldPhoto);
                    }
                }
            }
            catch (Exception exception) when (exception is EntityException || exception is DbUpdateException || exception is InvalidOperationException)
            {
                Trace.TraceError("{0}", exception);
                ShowError("Не удалось удалить товар. Обновите список и проверьте, не появился ли он в заказе.");
                return;
            }
            DialogResult = true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
