using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Windows;

namespace UP01.Shoes
{
    internal partial class OrderWindow : Window
    {
        private readonly int? orderId;

        internal OrderWindow(int? id)
        {
            InitializeComponent();
            orderId = id;
            Title = id.HasValue ? "Редактирование заказа" : "Добавление заказа";
            DeleteButton.Visibility = id.HasValue ? Visibility.Visible : Visibility.Collapsed;

            using (var context = Core.Open())
            {
                StatusBox.ItemsSource = context.Status.AsNoTracking().OrderBy(item => item.ID).ToList();
                PickupBox.ItemsSource = context.OrderPickUpPoint.AsNoTracking().OrderBy(item => item.Address).ToList();
                if (!id.HasValue)
                {
                    OrderDateBox.SelectedDate = DateTime.Today;
                    StatusBox.SelectedIndex = 0;
                    return;
                }

                var order = context.Order.AsNoTracking().Include(item => item.OrderProduct.Select(line => line.Product))
                    .SingleOrDefault(item => item.ID == id.Value);
                if (order == null)
                {
                    throw new InvalidOperationException("Заказ уже удалён.");
                }

                StatusBox.SelectedValue = order.StatusID;
                PickupBox.SelectedValue = order.OrderPickupPointID;
                OrderDateBox.SelectedDate = order.OrderDate;
                DeliveryDateBox.SelectedDate = order.DeliveryDate;
                ArticleBox.Text = order.Articles;
            }
        }

        private void SaveOrder(object sender, RoutedEventArgs e)
        {
            var deliveryDate = DeliveryDateBox.SelectedDate;
            if (!(StatusBox.SelectedValue is int statusId) || !(PickupBox.SelectedValue is int pickupId)
                || !OrderDateBox.SelectedDate.HasValue)
            {
                ShowError("Выберите статус, пункт выдачи и дату заказа.");
                return;
            }

            var orderDate = OrderDateBox.SelectedDate.Value;
            if ((statusId == 2 && !deliveryDate.HasValue) || deliveryDate < orderDate)
            {
                ShowError("Для завершённого заказа укажите дату выдачи. Она не может быть раньше даты заказа.");
                return;
            }
            // В Excel за каждым артикулом идёт количество. Для одного артикула достаточно его названия.
            var parts = ArticleBox.Text.Split(',');
            if (parts.Length == 1)
            {
                parts = new[] { parts[0], "1" };
            }
            SaveChanges(context =>
            {
                var articles = context.Product.Select(p => new { p.Article, p.ID }).ToList();
                var desired = new Dictionary<int, int>();
                for (int i = 0; i < parts.Length; i += 2)
                {
                    var article = parts[i].Trim();
                    var product = articles.FirstOrDefault(p => p.Article.Equals(article, StringComparison.OrdinalIgnoreCase));
                    if (product == null || desired.ContainsKey(product.ID) || i + 1 >= parts.Length
                        || !int.TryParse(parts[i + 1], out int count) || count <= 0)
                    {
                        throw new InvalidOperationException("Проверьте артикулы и количество. Укажите каждый артикул один раз, например А112Т4, 2, F635R4, 2.");
                    }
                    desired.Add(product.ID, count);
                }

                var order = orderId.HasValue ? context.Order.Include(item => item.OrderProduct)
                    .SingleOrDefault(item => item.ID == orderId.Value) : context.Order.Add(new Order());
                if (order == null)
                {
                    throw new InvalidOperationException("Заказ уже удалён.");
                }
                order.StatusID = statusId;
                order.OrderPickupPointID = pickupId;
                order.OrderDate = orderDate;
                order.DeliveryDate = deliveryDate;

                // Сохраняем существующие строки, чтобы изменение количества не создавало дубликат позиции.
                foreach (var item in order.OrderProduct.ToList())
                {
                    if (desired.TryGetValue(item.ProductID, out var amount))
                    {
                        item.ProductCount = amount;
                        desired.Remove(item.ProductID);
                    }
                    else
                    {
                        context.OrderProduct.Remove(item);
                    }
                }
                foreach (var line in desired)
                {
                    order.OrderProduct.Add(new OrderProduct { ProductID = line.Key, ProductCount = line.Value });
                }
            });
        }

        private void DeleteOrder(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(this, "Удалить заказ вместе с его позициями? Действие необратимо.",
                "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }
            SaveChanges(context =>
            {
                var order = context.Order.Include(item => item.OrderProduct).SingleOrDefault(item => item.ID == orderId.Value);
                if (order == null)
                {
                    throw new InvalidOperationException("Заказ уже удалён.");
                }
                context.OrderProduct.RemoveRange(order.OrderProduct.ToList());
                context.Order.Remove(order);
            });
        }

        private void SaveChanges(Action<ShoesContext> change)
        {
            try
            {
                using (var context = Core.Open())
                {
                    change(context);
                    context.SaveChanges();
                }
            }
            catch (InvalidOperationException exception)
            {
                ShowError(exception.Message);
                return;
            }
            catch (Exception exception) when (exception is EntityException || exception is DbUpdateException)
            {
                Trace.TraceError("{0}", exception);
                ShowError("Не удалось сохранить изменения. Проверьте подключение и актуальность выбранного заказа и товаров.");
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
