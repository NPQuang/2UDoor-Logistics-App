using _2UDoor.DAL;

var builder = WebApplication.CreateBuilder(args);

// 1. KÍCH HOẠT RAZOR PAGES (Thay vì AddControllersWithViews)
builder.Services.AddRazorPages();

// 2. Đăng ký DAL & Session (Giống hệt cũ)
builder.Services.AddScoped<AppDbContext>();
builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(30); });

var app = builder.Build();

if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseSession();

// 3. ĐỊNH TUYẾN RAZOR PAGES
app.MapRazorPages();

app.Run();