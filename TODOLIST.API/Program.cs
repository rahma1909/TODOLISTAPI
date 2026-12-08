
//how dotnet will pick the configartion of the correct file
//1.locally run==> there is one file inside the folder (run by ide)
//(launchsettings.json(propertises folder)) ==>profiles check folder
//in production we use windows authantication rather than sqlserver //multi env 
//qa person env , dev env ...etc
//////////////appsettings.json

namespace TODOLIST.API
{
    //follows top the bottom approach
    public class Program
    {
        public static void Main(string[] args)
        {
            //dependancy of the project
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            builder.Services.AddInfrastructure(builder.Configuration);
             builder.Services.AddOpenApi();

            var app = builder.Build();
            //=============================
            //use the dependancy
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
                //env
                //the order
                //1.if env is development in the program.cs then
                //go to the properties folder to the launchsettings.json
                //and choose the devenv which in appsettinges.dev
            {
           //evey method here is a middleware
                app.MapOpenApi();
                //
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
//git merging 2 branches 
//when??
//when i want to create or trying a new feature outside the master and after
//trying it and if it correct i will merge 2 branches and update the master