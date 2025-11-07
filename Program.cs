using GraphQL;
using GraphQL.Types;
using GraphQlProject.Interfaces;
using GraphQlProject.Query;
using GraphQlProject.Schema;
using GraphQlProject.Services;
using GraphQlProject.Type;
using GraphQL.Server.Ui.Playground;
using GraphQlProject.Mutation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();


builder.Services.AddTransient<IMenuRepository, MenuRepository>();
builder.Services.AddTransient<MenuType>();
builder.Services.AddTransient<MenuQuery>();
builder.Services.AddTransient<MenuInputType>();
builder.Services.AddTransient<MenuMutation>();

builder.Services.AddTransient<ISchema, MenuSchema>(); // this ISchema comes with gramph ql nuget package 


// lets enable the graphql supports here 
builder.Services.AddGraphQL(b => b.AddAutoSchema<ISchema>().AddSystemTextJson());



// start addthe data base context here

builder.Services.AddDbContext<GraphQlProject.Data.GraphQLDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// end of the database connection 

// strat of the addding teh cors policy 

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


// end of the cors policy here 


var app = builder.Build();





app.UseHttpsRedirection();

app.UseCors("AllowAngularApp");


// now lets add the graphical playground middleware t the application pipeline 
// this is like swagger , i guess , lets see 
// app.UseGraphQL("/graphql"); // this will be our endpoint for graphql queries
// app.UseGraphQL<ISchema>();  // we will pass ISchema interface here , which will tells us , that on which graphql path it will enable 


// app.UseGraphQLPlayground("/ui/playground");

app.UseGraphQLPlayground("/ui/playground");


app.UseGraphQL<ISchema>("/graphql");


app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "!!  Rajan Welcome to GraphQl api ");



app.Run();

