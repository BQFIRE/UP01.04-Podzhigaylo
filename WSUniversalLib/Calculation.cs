using System;

namespace WSUniversalLib
{
    public static class Calculation
    {
        /// <summary>Количество единиц закупки с запасом. Скидка задаётся в процентах.</summary>
        /// <returns>Округлённый вверх результат или -1 при недопустимых данных.</returns>
        public static int GetQuantityForOrder(int categoryId, int supplierId, int count,
            float price, float discount)
        {
            if (count <= 0 || price <= 0 || float.IsNaN(price) || float.IsInfinity(price)
                || discount < 0 || discount > 100 || float.IsNaN(discount))
                return -1;

            decimal coefficient;
            switch (categoryId)
            {
                case 1: coefficient = 1.15m; break;
                case 2: coefficient = 1.4m; break;
                case 3: coefficient = 2.05m; break;
                default: return -1;
            }

            decimal loss;
            switch (supplierId)
            {
                case 1: loss = 0.003m; break;
                case 2: loss = 0.0012m; break;
                default: return -1;
            }

            if (discount == 100)
                return 0;

            try
            {
                decimal unitPrice = (decimal)price * (1 - (decimal)discount / 100m);
                decimal quantity = count * unitPrice * coefficient / (1 - loss);
                return (int)Math.Ceiling(quantity);
            }
            catch (OverflowException)
            {
                return -1;
            }
        }
    }
}
