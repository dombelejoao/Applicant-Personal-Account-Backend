using Microsoft.Extensions.DependencyInjection;
using AutoMapper;

namespace Shared.Infrastructure.Mapping;

public static class MappingExtensions
{
  public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services, params Profile[] profiles)
  {
    var config = new MapperConfiguration(cfg =>
    {
      foreach (var profile in profiles)
        cfg.AddProfile(profile);
    });

    IMapper mapper = config.CreateMapper();
    services.AddSingleton(mapper);

    return services;
  }
}
