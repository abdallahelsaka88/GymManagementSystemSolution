using GymManagemen.DAL.Repositories.Classes;
using GymManagement.BLL.Services.Classes;
using GymManagemen.DAL.Repositories.Interfaces;
using GymManagement.BLL.Services.Interfaces;
using GymManagementSystemSolution.DbContexts;
using Microsoft.EntityFrameworkCore;
using GymManagemen.DAL;
using GymManagement.BLL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddScoped<IPlanRepository, PlanRepository>(); //Allow DI For PlanRepository (Scoped)
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); //Allow DI For GenericRepository (Scoped)
builder.Services.AddScoped<IMemberServices, MemberServices>();//builder.Services.AddTransient<IPlanRepository, PlanRepository>(); //Allow DI For PlanRepository (Transient)
                                                              //builder.Services.AddSingleton<IPlanRepository, PlanRepository>(); //Allow DI For PlanRepository (Singleton)
                                                              //builder.Services.AddScoped<GymDbContext>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ISessionService, SessionServices>();
builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfile()));
//Allow DI For GymDbContext (Scoped) With Options to Use SQL Server with Connection String
builder.Services.AddDbContext<GymDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
