using System.Linq;

namespace UP01.Shoes
{
    public partial class Order
    {
        public string Articles => string.Join(", ", OrderProduct.OrderBy(p => p.ID).Select(p => p.Product.Article));
        public string Details => $"Заказ № {ID}   |   Артикулы: {Articles}\nСтатус: {Status.Name}"
            + $"\nПункт выдачи: {OrderPickUpPoint.Address}\nДата заказа: {OrderDate:dd.MM.yyyy}";
        public string PickupDateText => "Дата выдачи\n" + (DeliveryDate?.ToString("dd.MM.yyyy") ?? "Не назначена");
    }
}
