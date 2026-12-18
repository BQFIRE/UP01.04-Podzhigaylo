using System.Linq;

namespace UP01.Shoes
{
    public partial class Order
    {
        public string Articles => string.Join(", ", OrderProduct.OrderBy(p => p.ID).Select(p => $"{p.Product.Article}, {p.ProductCount}"));
        public string Details => $"Артикул заказа: {Articles}\nСтатус: {Status.Name}"
            + $"\nПункт выдачи: {OrderPickUpPoint.Address}\nДата заказа: {OrderDate:dd.MM.yyyy}";
        public string PickupDateText => "Дата выдачи\n" + (DeliveryDate?.ToString("dd.MM.yyyy") ?? "Не назначена");
    }
}
