public class KitchenOrder
{
    public ProductData Product { get; }
    public CustomerMover Customer { get; }

    public KitchenOrder(
        ProductData product,
        CustomerMover customer
    )
    {
        Product = product;
        Customer = customer;
    }
}