namespace NorthWind.Sales.Backend.UseCases.CreateOrder;

internal class CreateOrderProductValidator(
    IQueriesRepository repository
) : IModelValidator<CreateOrderDto>
{
    readonly List<ValidationError> ErrorsField = [];

    public IEnumerable<ValidationError> Errors => ErrorsField;

    public ValidationConstraint Constraint =>
        ValidationConstraint.ValidateIfThereAreNoPreviousErrors;

    public async Task<bool> Validate(CreateOrderDto model)
    {
        IEnumerable<ProductUnitsInStock> RequiredQuantities =
            model.OrderDetails
            .GroupBy(d => d.ProductId)
            .Select(d => new ProductUnitsInStock(
                d.Key,
                (short)d.Sum(x => x.Quantity)));

        IEnumerable<int> ProductIds =
            RequiredQuantities.Select(d => d.ProductId);

        IEnumerable<ProductUnitsInStock> InStockQuantities =
            await repository.GetProductsUnitsInStock(ProductIds);

        var RequiredVsInStock =
            RequiredQuantities
            .GroupJoin(
                InStockQuantities,
                required => required.ProductId,
                inStock => inStock.ProductId,
                (oneRequired, manyInStock) => new { oneRequired, manyInStock }
            )
            .SelectMany(
                groupResult => groupResult.manyInStock.DefaultIfEmpty(),
                (groupResult, singleInStock) => new
                {
                    groupResult.oneRequired.ProductId,
                    Required = groupResult.oneRequired.UnitsInStock,
                    InStock = singleInStock?.UnitsInStock
                });

        foreach (var Item in RequiredVsInStock)
        {
            // ❌ PRODUCTO NO EXISTE
            if (!Item.InStock.HasValue)
            {
                string PropertyName =
                    GetPropertyNameWithIndex(model, Item.ProductId,
                    nameof(CreateOrderDetailDto.ProductId));

                var product = await repository.GetProduct(Item.ProductId);
                string productName = product?.Name ?? $"ID {Item.ProductId}";

                ErrorsField.Add(new ValidationError(PropertyName,
                    string.Format(
                        CreateOrderMessages.ProductIdNotFoundErrorTemplate,
                        productName
                    )));
            }
            else
            {
                // ❌ STOCK INSUFICIENTE
                if (Item.InStock < Item.Required)
                {
                    string PropertyName =
                        GetPropertyNameWithIndex(model, Item.ProductId,
                        nameof(CreateOrderDetailDto.Quantity));

                    var product = await repository.GetProduct(Item.ProductId);
                    string productName = product?.Name ?? $"ID {Item.ProductId}";

                    ErrorsField.Add(new ValidationError(PropertyName,
                        string.Format(
                            CreateOrderMessages.UnitsInStockLessThanQuantityErrorTemplate,
                            Item.Required,
                            Item.InStock,
                            productName
                        )));
                }
            }
        }

        return !ErrorsField.Any();
    }

    string GetPropertyNameWithIndex(
        CreateOrderDto model,
        int productId,
        string propertyName)
    {
        var OrderDetail = model.OrderDetails
            .First(i => i.ProductId == productId);

        var OrderDetailIndex = model.OrderDetails.ToList()
            .IndexOf(OrderDetail);

        return string.Format(
            "{0}[{1}].{2}",
            nameof(model.OrderDetails),
            OrderDetailIndex,
            propertyName
        );
    }
}