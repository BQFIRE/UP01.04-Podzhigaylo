using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Shoes
{
    internal partial class OrderWindow : Window
    {
        private readonly int? orderId;
        private readonly ObservableCollection<Line> lines = new ObservableCollection<Line>();

        internal OrderWindow(int? id)
        {
            InitializeComponent();
            orderId = id;
            Title = id.HasValue ? "Редактирование заказа" : "Добавление заказа";
            DeleteButton.Visibility = id.HasValue ? Visibility.Visible : Visibility.Collapsed;
            OrderId.Visibility = DeleteButton.Visibility;
            LineGrid.ItemsSource = lines;

            using (var context = Core.Open())
            {
                StatusBox.ItemsSource = context.Status.AsNoTracking().OrderBy(item => item.ID).ToList();
                PickupBox.ItemsSource = context.OrderPickUpPoint.AsNoTracking().OrderBy(item => item.Address).ToList();
                // В исходном файле часть заказов оформлена на сотрудников. При правке сохраняем их ФИО.
                var currentOrderId = id.GetValueOrDefault();
                ClientBox.ItemsSource = context.User.AsNoTracking().Where(item => item.RoleID == Core.ClientRole
                      || item.Order.Any(existingOrder => existingOrder.ID == currentOrderId)).OrderBy(item => item.Name).ToList();
                var catalog = context.Product.AsNoTracking().OrderBy(item => item.Article).ToList();
                ProductBox.ItemsSource = catalog.Select(product => new Line(product, 1)).ToList();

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

                OrderId.Text = $"Заказ № {order.ID}";
                StatusBox.SelectedValue = order.StatusID;
                PickupBox.SelectedValue = order.OrderPickupPointID;
                ClientBox.SelectedValue = order.ClientID;
                PickupCodeBox.Text = order.PickUpCode;
                OrderDateBox.SelectedDate = order.OrderDate;
                DeliveryDateBox.SelectedDate = order.DeliveryDate;
                foreach (var line in order.OrderProduct.OrderBy(item => item.ID))
                {
                    lines.Add(new Line(line.Product, line.ProductCount));
                }
            }
        }

        private void SetLine(object sender, RoutedEventArgs e)
        {
            if (!(ProductBox.SelectedItem is Line product) || !int.TryParse(CountBox.Text, out var count) || count <= 0)
            {
                ShowError("Выберите товар и укажите положительное целое количество.");
                return;
            }

            var replacement = new Line(product.ID, product.Article, product.Name, count);
            var existing = lines.FirstOrDefault(line => line.ID == product.ID);
            if (existing == null)
            {
                lines.Add(replacement);
            }
            else
            {
                lines[lines.IndexOf(existing)] = replacement;
            }
            LineGrid.SelectedItem = replacement;
        }

        private void LineSelected(object sender, SelectionChangedEventArgs e)
        {
            if (LineGrid.SelectedItem is Line line)
            {
                ProductBox.SelectedValue = line.ID;
                CountBox.Text = line.Count.ToString();
            }
        }

        private void RemoveLine(object sender, RoutedEventArgs e)
        {
            if (LineGrid.SelectedItem is Line line)
            {
                lines.Remove(line);
            }
        }

        private void SaveOrder(object sender, RoutedEventArgs e)
        {
            var pickupCode = PickupCodeBox.Text.Trim();
            var deliveryDate = DeliveryDateBox.SelectedDate;
            if (!(ClientBox.SelectedValue is int clientId) || !(StatusBox.SelectedValue is int statusId)
                || !(PickupBox.SelectedValue is int pickupId) || !OrderDateBox.SelectedDate.HasValue || pickupCode.Length == 0)
            {
                ShowError("Выберите клиента, статус и пункт выдачи. Укажите дату заказа и код выдачи.");
                return;
            }

            var orderDate = OrderDateBox.SelectedDate.Value;
            if ((statusId == 2 && !deliveryDate.HasValue) || deliveryDate < orderDate)
            {
                ShowError("Для завершённого заказа укажите дату выдачи. Она не может быть раньше даты заказа.");
                return;
            }
            if (lines.Count == 0)
            {
                ShowError("Добавьте в заказ хотя бы один товар.");
                return;
            }

            SaveChanges(context =>
            {
                var order = orderId.HasValue ? context.Order.Include(item => item.OrderProduct)
                    .SingleOrDefault(item => item.ID == orderId.Value) : context.Order.Add(new Order());
                if (order == null)
                {
                    throw new InvalidOperationException("Заказ уже удалён.");
                }
                order.ClientID = clientId;
                order.StatusID = statusId;
                order.OrderPickupPointID = pickupId;
                order.PickUpCode = pickupCode;
                order.OrderDate = orderDate;
                order.DeliveryDate = deliveryDate;

                // Сохраняем существующие строки, чтобы изменение количества не создавало дубликат позиции.
                var desired = lines.ToDictionary(line => line.ID);
                foreach (var item in order.OrderProduct.ToList())
                {
                    if (desired.TryGetValue(item.ProductID, out var line))
                    {
                        item.ProductCount = line.Count;
                        desired.Remove(item.ProductID);
                    }
                    else
                    {
                        context.OrderProduct.Remove(item);
                    }
                }
                foreach (var line in desired.Values)
                {
                    order.OrderProduct.Add(new OrderProduct { ProductID = line.ID, ProductCount = line.Count });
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
            catch (Exception exception) when (exception is EntityException || exception is DbUpdateException || exception is InvalidOperationException)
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

        private sealed class Line
        {
            internal Line(Product product, int count) : this(product.ID, product.Article, product.Name, count)
            {
            }

            internal Line(int id, string article, string name, int count)
            {
                ID = id;
                Article = article;
                Name = name;
                Count = count;
            }

            public int ID { get; }
            public string Article { get; }
            public string Name { get; }
            public int Count { get; }
            public string Label => Article + " — " + Name;
            public string Summary => Label + " (" + Count + " шт.)";
        }
    }
}
