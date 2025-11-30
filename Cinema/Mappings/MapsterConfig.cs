using CinemaAdmin.DTOs;
using CinemaAdmin.Models;
using Mapster;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<MovieCreateDto, Movie>
            .NewConfig()
            .Ignore(dest => dest.MovieId)
            .IgnoreNullValues(true);

        TypeAdapterConfig<MovieUpdateDto, Movie>
            .NewConfig()
            .Ignore(dest => dest.MovieId)
            .IgnoreNullValues(true);
    }
}
