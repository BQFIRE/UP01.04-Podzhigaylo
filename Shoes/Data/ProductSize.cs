namespace UP01.Shoes
{
    public partial class ProductSize
    {
        public int ID { get; set; }
        public int ProductID { get; set; }
        public int ShoeSize { get; set; }
        public int Quantity { get; set; }

        public virtual Product Product { get; set; }
    }
}
