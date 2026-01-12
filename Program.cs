using LibraryManagementSystem.Models.Interfaces;
using LibraryManagementSystem.Models.Repositories;
using LibraryManagementSystem.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using LibraryManagementSystem.Authorization.Requirements;
using LibraryManagementSystem.Authorization.Handlers;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Hubs;
using LibraryManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection")
    ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddControllersWithViews();


builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MemberOwnerAuthorizationHandler>();
builder.Services.AddScoped<IAuthorizationHandler, IssueRecordOwnerAuthorizationHandler>();

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IIssueRecordRepository, IssueRecordRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();


builder.Services.AddAuthorization(options =>
{
    // Book policies
    options.AddPolicy("Book.Read", policy => policy.Requirements.Add(new PermissionRequirement("Book.Read")));
    options.AddPolicy("Book.Write", policy => policy.Requirements.Add(new PermissionRequirement("Book.Write")));
    options.AddPolicy("Book.Delete", policy => policy.Requirements.Add(new PermissionRequirement("Book.Delete")));

    // Member policies
    options.AddPolicy("Member.Read", policy => policy.Requirements.Add(new PermissionRequirement("Member.Read")));
    options.AddPolicy("Member.Write", policy => policy.Requirements.Add(new PermissionRequirement("Member.Write")));
    options.AddPolicy("Member.Delete", policy => policy.Requirements.Add(new PermissionRequirement("Member.Delete")));
    options.AddPolicy("Member.Profile", policy => policy.Requirements.Add(new PermissionRequirement("Member.Profile")));

    // Issue policies
    options.AddPolicy("Issue.Read", policy => policy.Requirements.Add(new PermissionRequirement("Issue.Read")));
    options.AddPolicy("Issue.Write", policy => policy.Requirements.Add(new PermissionRequirement("Issue.Write")));
    options.AddPolicy("Issue.Return", policy => policy.Requirements.Add(new PermissionRequirement("Issue.Return")));
    options.AddPolicy("Issue.Delete", policy => policy.Requirements.Add(new PermissionRequirement("Issue.Delete")));

    // Dashboard policies
    options.AddPolicy("Dashboard.View", policy => policy.Requirements.Add(new PermissionRequirement("Dashboard.View")));
    options.AddPolicy("Dashboard.Admin", policy => policy.Requirements.Add(new PermissionRequirement("Dashboard.Admin")));
});
builder.Services.AddSignalR();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapHub<LibraryHub>("/libraryHub");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.InitializeAsync(services);
}

app.Run();