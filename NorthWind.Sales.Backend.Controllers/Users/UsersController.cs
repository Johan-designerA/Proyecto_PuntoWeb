namespace Microsoft.AspNetCore.Builder;

public static class UsersController
{
    public static WebApplication UseUsersController(this WebApplication app)
    {
        var group = app.MapGroup(EndPoints.Users)
            .RequireAuthorization();

        group.MapGet("/me",
            async (IUsersService service) =>
            {
                var user = await service.GetCurrentAsync();
                return user is null ? Results.NotFound() : Results.Ok(user);
            });

        group.MapPut("/me/foto-perfil",
            async (UpdateProfilePhotoDto profilePhoto, IUsersService service) =>
                Results.Ok(await service.UpdateCurrentProfilePhotoAsync(profilePhoto)));


        group.MapGet(string.Empty,
    async (int pageNumber, int pageSize, string? field, string? value, IUsersService service) =>
        await service.GetPagedAsync(new PagedRequestDto
        {
            PageNumber = pageNumber == 0 ? 1 : pageNumber,
            PageSize = pageSize == 0 ? 10 : pageSize,
            Field = field,
            Value = value
        }));



        group.MapGet("/{userId}",
            async (string userId, IUsersService service) =>
            {
                var user = await service.GetByIdAsync(userId);
                return user is null ? Results.NotFound() : Results.Ok(user);
            });

        group.MapPost(string.Empty,
            async (CreateUserDto user, IUsersService service) =>
                Results.Ok(await service.CreateAsync(user)));

        group.MapPut("/{userId}",
            async (string userId, UpdateUserDto user, IUsersService service) =>
                Results.Ok(await service.UpdateAsync(userId, user)));

        group.MapDelete("/{userId}",
            async (string userId, IUsersService service) =>
            {
                await service.DeleteAsync(userId);
                return Results.NoContent();
            });

        return app;
    }
}
