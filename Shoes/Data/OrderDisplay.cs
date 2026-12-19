using System.Linq;
using WSUniversalLib;

namespace UP01.Shoes
{
    public partial class Order
    {
        public string Articles => string.Join(", ", OrderProduct.OrderBy(p => p.ID).Select(p => $"{p.Product.Article}, {p.ProductCount}"));
        public string Purchase => string.Join(", ", OrderProduct.OrderBy(p => p.ID).Select(line =>
        {
            var product = line.Product;
            int quantity = Calculation.GetQuantityForOrder(product.CategoryID, product.SupplierID,
                line.ProductCount, (float)product.Price, product.Discount);
            return product.Article + " — " + (quantity < 0 ? "нет расчёта" : quantity + " усл. ед.");
        }));

        public string Details => $"Артикул заказа: {Articles}\nСтатус: {Status.Name}"
            + $"\nПункт выдачи: {OrderPickUpPoint.Address}\nДата заказа: {OrderDate:dd.MM.yyyy}\nЗакупка: {Purchase}";
        public string PickupDateText => "Дата выдачи\n" + (DeliveryDate?.ToString("dd.MM.yyyy") ?? "Не назначена");
    }
}
