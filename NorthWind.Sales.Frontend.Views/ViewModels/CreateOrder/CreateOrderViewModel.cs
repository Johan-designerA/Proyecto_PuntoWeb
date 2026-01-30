
namespace NorthWind.Sales.Frontend.Views.ViewModels.CreateOrder;

public class CreateOrderViewModel(ICreateOrderGateway gateway,
IModelValidatorHub<CreateOrderViewModel> validator)
{
    public IModelValidatorHub<CreateOrderViewModel> Validator => validator;

    #region Propiedades relacionadas a CreateOrderDto
    public string CustomerId { get; set; }
    public string ShipAddress { get; set; }
    public string ShipCity { get; set; }
    public string ShipCountry { get; set; }
    public string ShipPostalCode { get; set; }
    public List<CreateOrderDetailViewModel> OrderDetails { get; set; } = [];
    #endregion
    public string InformationMessage { get; private set; }
    public void AddNewOrderDetailItem()
    {
        OrderDetails.Add(
        new CreateOrderDetailViewModel());
    }
    public async Task Send()
    {
        InformationMessage = "";
        var OrderId = await gateway.CreateOrderAsync(
        (CreateOrderDto)this);
        InformationMessage = string.Format(
        CreateOrderMessages.CreatedOrderTemplate, OrderId);
    }
    public static explicit operator CreateOrderDto(
    CreateOrderViewModel model) =>
    new CreateOrderDto(
    model.CustomerId, model.ShipAddress, model.ShipCity,
    model.ShipCountry, model.ShipPostalCode,
    model.OrderDetails.Select(d => new CreateOrderDetailDto(
    d.ProductId, d.UnitPrice, d.Quantity)
    ));
}
