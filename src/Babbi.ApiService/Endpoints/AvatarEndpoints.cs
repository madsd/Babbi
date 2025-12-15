using Babbi.ApiService.AppData;
using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Endpoints;

/// <summary>
/// Avatar listing endpoint.
/// </summary>
public static class AvatarEndpoints
{
    public static void MapAvatarEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/avatars", GetAvatars)
            .WithName("GetAvatars")
            .WithTags("avatars")
            .Produces<List<Avatar>>(StatusCodes.Status200OK);
    }
    
    private static IResult GetAvatars(AppDataLoader appData)
    {
        var avatars = appData.GetAvatars();
        return Results.Ok(avatars);
    }
}
