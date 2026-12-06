using Microsoft.EntityFrameworkCore;
using TODO.Infrastructure;

namespace TODOLIST.API
{
    public static class DependancyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration Configration)
        {
          //  we will provide the connectionstring which is in infra inject it into presentation layer
            var ConnectionStrings =
                Configration.GetConnectionString("ConnectionStrings");
            services.AddDbContext<TODOLISTDbContext>(options =>
            options.UseSqlServer(ConnectionStrings));
  //;            //entity fcore ref here

            return services;

        }
    }
}
