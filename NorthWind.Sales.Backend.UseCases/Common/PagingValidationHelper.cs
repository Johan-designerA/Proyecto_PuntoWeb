namespace NorthWind.Sales.Backend.UseCases.Common;

internal static class PagingValidationHelper
{
    public static void Validate(PagedRequestDto request)
    {
        List<ValidationError> errors = [];

        if (request.PageNumber <= 0)
        {
            errors.Add(new ValidationError(nameof(request.PageNumber),
                "El número de página debe ser mayor que cero."));
        }

        if (request.PageSize <= 0)
        {
            errors.Add(new ValidationError(nameof(request.PageSize),
                "El tamaño de página debe ser mayor que cero."));
        }
        else if (request.PageSize > 100)
        {
            errors.Add(new ValidationError(nameof(request.PageSize),
                "El tamaño de página no puede ser mayor a 100."));
        }

        if (errors.Any())
        {
            throw new ValidationException(errors);
        }
    }
}
