namespace NorthWind.Sales.Backend.Repositories.Repositories;

internal class QueriesRepository(INorthWindSalesQueriesDataContext context) :
IQueriesRepository
{
    public async Task<decimal?> GetCustomerCurrentBalance(string customerId)
    {
        var Queryable = context.Customers
        .Where(c => c.Id == customerId)
        .Select(c => new { c.CurrentBalance });
        var result = await context.FirstOrDefaultAync(Queryable);
        return result?.CurrentBalance;
    }

    public async Task<IEnumerable<ProductUnitsInStock>>
    GetProductsUnitsInStock(IEnumerable<int> productIds)
    {
        var Queryable = context.Products
        .Where(p => productIds.Contains(p.Id))
        .Select(p => new ProductUnitsInStock(
        p.Id, p.UnitsInStock));
        return await context.ToListAsync(Queryable);
    }

    public async Task<PagedResultDto<CustomerDto>> GetCustomers(PagedRequestDto request)
    {
        IQueryable<Customer> query = context.Customers;

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchRaw = request.Search.Trim();
            var field = request.Field?.Trim().ToLower();

            switch (field)
            {
                case "id":
                    query = query.Where(c =>
                        c.Id.Contains(searchRaw));
                    break;

                case "name":
                    query = query.Where(c =>
                        EF.Functions.Like(c.Name, $"{searchRaw}%"));
                    break;

                // 👇 NUEVO
                case "lastname":
                case "apellido":
                    query = query.Where(c =>
                        EF.Functions.Like(c.LastName, $"{searchRaw}%"));
                    break;

                // 👇 OPCIONAL PRO
                case "fullname":
                case "nombre":
                    query = query.Where(c =>
                        EF.Functions.Like(c.Name, $"{searchRaw}%") ||
                        EF.Functions.Like(c.LastName, $"{searchRaw}%"));
                    break;

                case "balance":
                case "currentbalance":
                    if (decimal.TryParse(searchRaw, out var balance))
                    {
                        query = query.Where(c =>
                            c.CurrentBalance == balance);
                    }
                    break;

                case "estado":
                    if (bool.TryParse(searchRaw, out var customerEstado))
                    {
                        query = query.Where(c => c.Estado == customerEstado);
                    }
                    break;

                default:
                    break;
            }
        }

        int totalCount = await context.CountAsync(query);

        var items = await context.ToListAsync(
            query
                .OrderBy(c => c.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    LastName = c.LastName, // 👈 IMPORTANTE
                    CurrentBalance = c.CurrentBalance,
                    Estado = c.Estado
                })
        );

        return CreatePagedResult(items.ToList(), request, totalCount);
    }

    public async Task<CustomerDto?> GetCustomer(string customerId) =>
        await context.SingleOrDefaultAsync(context.Customers
            .Where(c => c.Id == customerId)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                LastName = c.LastName,
                CurrentBalance = c.CurrentBalance,
                Estado = c.Estado
            }));

    public Task<bool> CustomerHasOrders(string customerId) =>
        context.AnyAsync(context.Orders.Where(o => o.CustomerId == customerId));

    public async Task<PagedResultDto<ProductDto>> GetProducts(PagedRequestDto request)
    {
        IQueryable<Product> query = context.Products;

        // 🔥 SOLO VALIDAMOS SEARCH
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchRaw = request.Search.Trim();
            var field = request.Field?.Trim().ToLower();

            Console.WriteLine($"APLICANDO FILTRO: {field} = {searchRaw}");

            switch (field)
            {
                case "name":
                    query = query.Where(p =>
                        EF.Functions.Like(p.Name, $"{searchRaw}%"));
                    break;

                case "id":
                    if (int.TryParse(searchRaw, out var id))
                        query = query.Where(p => p.Id == id);
                    break;

                case "unitsinstock":
                case "stock":
                    if (int.TryParse(searchRaw, out var stock))
                        query = query.Where(p => p.UnitsInStock == stock);
                    break;

                case "unitprice":
                case "price":
                    var price = ParsePrice(searchRaw);

                    if (price.HasValue)
                        query = query.Where(p => p.UnitPrice == price.Value);
                    break;

                case "estado":
                    if (bool.TryParse(searchRaw, out var productEstado))
                    {
                        query = query.Where(p => p.Estado == productEstado);
                    }
                    break;

                default:
                    break;
            }
        }

        int totalCount = await context.CountAsync(query);

        var items = await context.ToListAsync(
            query
                // 🔥 AQUÍ ESTÁ EL FIX
                .OrderBy(p => p.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    UnitsInStock = p.UnitsInStock,
                    UnitPrice = p.UnitPrice,
                    Estado = p.Estado,
                    Iva = p.Iva,
                    Imagen = p.Imagen
                })
        );

        return CreatePagedResult(items.ToList(), request, totalCount);
    }


    static decimal? ParsePrice(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var cleaned = value
            .Replace("$", "")
            .Replace(" ", "")
            .Trim();

        return decimal.TryParse(
            cleaned,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out var result
        ) ? result : null;
    }
    public async Task<ProductDto?> GetProduct(int productId) =>
        await context.SingleOrDefaultAsync(context.Products
            .Where(p => p.Id == productId)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                UnitsInStock = p.UnitsInStock,
                UnitPrice = p.UnitPrice,
                Estado = p.Estado,
                Iva = p.Iva,
                Imagen = p.Imagen
            }));

    public Task<bool> ProductHasOrders(int productId) =>
        context.AnyAsync(context.OrderDetails.Where(d => d.ProductId == productId));

    public async Task<PagedResultDto<SaleSummaryDto>> GetSales(PagedRequestDto request)
    {
        var query =
            from order in context.Orders
            join customer in context.Customers on order.CustomerId equals customer.Id
            select new { order, customer };

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var raw = request.Search.Trim();

            string field = "";
            string searchRaw = raw;

            // 🔥 PARSEAR field:value
            if (raw.Contains(":"))
            {
                var parts = raw.Split(':', 2);
                field = parts[0].Trim().ToLower();
                searchRaw = parts[1].Trim();
            }

            switch (field)
            {
                // 🔥 ID DE VENTA
                case "id":
                    if (int.TryParse(searchRaw, out var saleId))
                    {
                        query = query.Where(x => x.order.Id == saleId);
                    }
                    break;

                // 🔥 ID DEL CLIENTE
                case "customerid":
                    query = query.Where(x =>
                        x.customer.Id.Contains(searchRaw));
                    break;

                // 🔥 NOMBRE
                case "customername":
                case "name":
                    query = query.Where(x =>
                        EF.Functions.Like(x.customer.Name, $"{searchRaw}%"));
                    break;

                // 🔥 APELLIDO (AQUÍ ESTÁ TU CLAVE)
                case "customerlastname":
                case "lastname":
                case "apellido":
                    query = query.Where(x =>
                        EF.Functions.Like(x.customer.LastName, $"{searchRaw}%"));
                    break;

                // 🔥 CIUDAD
                case "shipcity":
                case "city":
                    query = query.Where(x =>
                        EF.Functions.Like(x.order.ShipCity, $"{searchRaw}%"));
                    break;

                // 🔥 PAÍS
                case "shipcountry":
                case "country":
                    query = query.Where(x =>
                        EF.Functions.Like(x.order.ShipCountry, $"{searchRaw}%"));
                    break;

                // 🔥 FECHA
                case "orderdate":
                case "date":
                    if (DateTime.TryParse(searchRaw, out var date))
                    {
                        query = query.Where(x =>
                            x.order.OrderDate.Date == date.Date);
                    }
                    break;

                default:
                    break;
            }
        }

        int totalCount = await context.CountAsync(query);

        /*
        var items = await context.ToListAsync(query
            .OrderByDescending(x => x.order.OrderDate)
            .ThenByDescending(x => x.order.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .GroupJoin(
                context.OrderDetails,
                x => x.order.Id,
                detail => detail.OrderId,
                (x, details) => new SaleSummaryDto
                {
                    Id = x.order.Id,
                    CustomerId = x.customer.Id,
                    CustomerName = x.customer.Name,
                    CustomerLastName = x.customer.LastName,
                    OrderDate = x.order.OrderDate,
                    ShipAddress = x.order.ShipAddress,
                    ShipCity = x.order.ShipCity,
                    ShipCountry = x.order.ShipCountry,
                    ShipPostalCode = x.order.ShipPostalCode,
                    TotalAmount = details.Sum(d => d.UnitPrice * d.Quantity),
                    TotalItems = details.Sum(d => (int)d.Quantity),
                    TotalProducts = details.Count()
                }));

        return CreatePagedResult(items.ToList(), request, totalCount);*/
        var items = await context.ToListAsync(query
            .OrderByDescending(x => x.order.OrderDate)
            .ThenByDescending(x => x.order.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .GroupJoin(
                context.OrderDetails,
                x => x.order.Id,
                detail => detail.OrderId,
                (x, details) => new { x.order, x.customer, details }
            )
        );

        // Mapeamos en memoria procesando el IVA mediante la navegación al Producto
        var dtos = items.Select(x => new SaleSummaryDto
        {
            Id = x.order.Id,
            CustomerId = x.customer.Id,
            CustomerName = x.customer.Name,
            CustomerLastName = x.customer.LastName,
            OrderDate = x.order.OrderDate,
            ShipAddress = x.order.ShipAddress,
            ShipCity = x.order.ShipCity,
            ShipCountry = x.order.ShipCountry,
            ShipPostalCode = x.order.ShipPostalCode,

            // 🔥 CORRECCIÓN: Sumamos buscando el IVA de cada producto en el contexto
            TotalAmount = x.details.Sum(d =>
            {
                var product = context.Products.FirstOrDefault(p => p.Id == d.ProductId);
                decimal ivaRate = product?.Iva ?? 0;
                return (d.UnitPrice * (1 + ivaRate)) * d.Quantity;
            }),

            TotalItems = x.details.Sum(d => (int)d.Quantity),
            TotalProducts = x.details.Count()
        }).ToList();

        return CreatePagedResult(dtos, request, totalCount);
    }

    public async Task<SaleDetailDto?> GetSale(int saleId, PagedRequestDto request)
    {
        var sale = await context.SingleOrDefaultAsync((
            from order in context.Orders
            join customer in context.Customers on order.CustomerId equals customer.Id
            where order.Id == saleId
            select new
            {
                order.Id,
                order.CustomerId,
                CustomerName = customer.Name,
                CustomerLastName = customer.LastName,
                order.OrderDate,
                order.ShipAddress,
                order.ShipCity,
                order.ShipCountry,
                order.ShipPostalCode
            }));

        if (sale is null)
        {
            return null;
        }

        var detailsQuery =
            from detail in context.OrderDetails
            join product in context.Products on detail.ProductId equals product.Id
            where detail.OrderId == saleId
            select new SaleDetailLineDto
            {
                ProductId = detail.ProductId,
                ProductName = product.Name,
                UnitPrice = detail.UnitPrice,
                Quantity = detail.Quantity,
                LineTotal = (detail.UnitPrice * (1 + product.Iva)) * detail.Quantity,
                Iva = product.Iva
            };

        int totalCount = await context.CountAsync(detailsQuery);
        decimal totalAmount = totalCount == 0 ? 0 : await context.SumAsync(detailsQuery.Select(d => d.LineTotal));
        int totalItems = totalCount == 0 ? 0 : await context.SumAsync(detailsQuery.Select(d => (int)d.Quantity));

        IEnumerable<SaleDetailLineDto> items = await context.ToListAsync(detailsQuery
            .OrderBy(d => d.ProductName)
            .ThenBy(d => d.ProductId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            );

        return new SaleDetailDto
        {
            Id = sale.Id,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            CustomerLastName = sale.CustomerLastName,
            OrderDate = sale.OrderDate,
            ShipAddress = sale.ShipAddress,
            ShipCity = sale.ShipCity,
            ShipCountry = sale.ShipCountry,
            ShipPostalCode = sale.ShipPostalCode,
            TotalAmount = totalAmount,
            TotalItems = totalItems,
            Details = CreatePagedResult(items.ToList(), request, totalCount)
        };
    }

    private static PagedResultDto<T> CreatePagedResult<T>(
        IReadOnlyCollection<T> items,
        PagedRequestDto request,
        int totalCount) =>
        new()
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };

    public async Task<IEnumerable<CountryDto>> GetCountries() =>
        await context.ToListAsync(context.Countries
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name
            }));

    public async Task<IEnumerable<CityDto>> GetCitiesByCountry(int countryId) =>
        await context.ToListAsync(context.Cities
            .Where(c => c.CountryId == countryId)
            .OrderBy(c => c.Name)
            .Select(c => new CityDto
            {
                Id = c.Id,
                Name = c.Name,
                CountryId = c.CountryId
            }));

    public async Task<IEnumerable<PostalCodeDto>> GetPostalCodesByCity(int cityId) =>
        await context.ToListAsync(context.PostalCodes
            .Where(p => p.CityId == cityId)
            .OrderBy(p => p.Code)
            .Select(p => new PostalCodeDto
            {
                Id = p.Id,
                Code = p.Code,
                CityId = p.CityId
            }));
}
