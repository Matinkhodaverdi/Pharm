using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pharm.DataAccess.Data;
using Pharm.DataAccess.Interface;
using Pharm.DataAccess.Interface.CategoryInterface;
using Pharm.DataAccess.Interface.ShoppingCartInterface;
using Pharm.DataAccess.Services;
using Pharm.DataAccess.Services.CategoryServices;
using Pharm.DataAccess.Services.ShoppingCartServices;
using Pharm.Models.Models;
using Pharm.Utility;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddDefaultTokenProviders()
    .AddEntityFrameworkStores<ApplicationDbContext>();



//builder.Services.AddIdentity<Users, IdentityRole>(options =>
//{
//    options.Password.RequireNonAlphanumeric = false;
//    options.Password.RequiredLength = 8;
//    options.Password.RequireUppercase = false;
//    options.Password.RequireLowercase = false;
//    options.User.RequireUniqueEmail = true;
//    options.SignIn.RequireConfirmedAccount = false;
//    options.SignIn.RequireConfirmedEmail = false;
//    options.SignIn.RequireConfirmedPhoneNumber = false;
//})
//    .AddEntityFrameworkStores<ApplicationDbContext>()
//    .AddDefaultTokenProviders();

builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/Access/AccessDenied";
});

#region Scope

builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.AddScoped<IBrandServices, BrandServices>();
builder.Services.AddScoped<IAroundTheChestServices, AroundTheChestServices>();
builder.Services.AddScoped<IColorServices, ColorServices>();
builder.Services.AddScoped<IScaleServices , ScaleServices>();
builder.Services.AddScoped<IMassageServices, MassageServices>();
builder.Services.AddScoped<IPressureServices, PressureServices>();
builder.Services.AddScoped<IOptometryServices, OptometryServices>();
builder.Services.AddScoped<IFumigationServices, FumigationServices>();
builder.Services.AddScoped<IOxygenGeneratorServices, OxygenGeneratorServices>();
builder.Services.AddScoped<IWheelchairServices, WheelchairServices>();
builder.Services.AddScoped<IThermometerServices, ThermometerServices>();
builder.Services.AddScoped<IBloodSugarServices, BloodSugarServices>();
builder.Services.AddScoped<IPurificationServices, PurificationServices>();
builder.Services.AddScoped<ILiftServices, LiftServices>();
builder.Services.AddScoped<ITrolleyServices, TrolleyServices>();
builder.Services.AddScoped<IPhysiotherapyServices, PhysiotherapyServices>();
builder.Services.AddScoped<ITioletServices, TioletServices>();
builder.Services.AddScoped<IBedServices , BedServices>();
builder.Services.AddScoped<IProsthesisServices, ProsthesisServices>();
builder.Services.AddScoped<IMicroneedlingPenServices, MicroneedlingPenServices>();
builder.Services.AddScoped<ISlimmingBeltServices, SlimmingBeltServices>();
builder.Services.AddScoped<IGenSurgeryServices, GenSurgeryServices>();
builder.Services.AddScoped<ISurgicalBraServices, SurgicalBraServices>();
builder.Services.AddScoped<ISutureThreadServices, SutureThreadServices>();
builder.Services.AddScoped<IOstomyPasteServices, OstomyPasteServices>();
builder.Services.AddScoped<IUrostomBagServices, UrostomBagServices>();
builder.Services.AddScoped<IOstomyPowderServices, OstomyPowderServices>();
builder.Services.AddScoped<IGloveServices, GloveServices>();
builder.Services.AddScoped<ILatexServices, LatexServices>();
builder.Services.AddScoped<INitrileServices, NitrileServices>();
builder.Services.AddScoped<IHandSanitizerServices, HandSanitizerServices>();
builder.Services.AddScoped<ISurfaceServices, SurfaceServices>();
builder.Services.AddScoped<IECGPaperServices, ECGPaperServices>();
builder.Services.AddScoped<IAbslangServices, AbslangServices>();
builder.Services.AddScoped<IWashingSetServices, WashingSetServices>();
builder.Services.AddScoped<INasalTamponServices, NasalTamponServices>();
builder.Services.AddScoped<IEpiduralNeedleServices, EpiduralNeedleServices>();
builder.Services.AddScoped<IAcupunctureNeedleServices, AcupunctureNeedleServices>();
builder.Services.AddScoped<IDressingGauzeServices, DressingGauzeServices>();
builder.Services.AddScoped<IPatientMattressServices, PatientMattressServices>();
builder.Services.AddScoped<IEyeMollageServices, EyeMollageServices>();
builder.Services.AddScoped<IMuscleMollageServices, MuscleMollageServices>();
builder.Services.AddScoped< IMollageBreathingServices, MollageBreathingServices>();
builder.Services.AddScoped<IDentalMollageServices, DentalMollageServices>();
builder.Services.AddScoped<IRoleServices, RoleServices>();


#endregion

#region CategoryScope
builder.Services.AddScoped<IEnumServices, EnumServives>();

builder.Services.AddScoped<IScaleCategoryServices, ScaleCategoryServices>();
builder.Services.AddScoped<IThermometerCategoryServices, ThermometerCategoryServices>();
builder.Services.AddScoped<IMassageCategoryServices, MassageCategoryServices>();
builder.Services.AddScoped<IPressureCategoryServices, PressureCategoryServices>();
builder.Services.AddScoped<IWheelchairCategoryServices, WheelchairCategorieservices>();
builder.Services.AddScoped<IBloodSugarCategoryServices, BloodSugarCategoryServices>();
builder.Services.AddScoped<IOptometryCategoryServices, OptometryCategoryServices>();
builder.Services.AddScoped<IFumigationCategoryServices, FumigationCategoryServices>();
builder.Services.AddScoped<IOxygenGeneratorCategoryServices, OxygenGeneratorCategoryServices>();
builder.Services.AddScoped<IPurificationCategoryServices, PurificationCategoryServices>();
builder.Services.AddScoped<ILiftCategoryServices, LiftCategoryServices>();
builder.Services.AddScoped<IPhysiotherapyCategoryServices, PhysiotherapyCategoryServices>();
builder.Services.AddScoped<IBedCategoryServices, BedCategoryServices>();
builder.Services.AddScoped<ITioletCategoryServices, TioletCategoryServices>();
builder.Services.AddScoped<ITrolleyCategoryServices, TrolleyCategoryServices>();
builder.Services.AddScoped<IModelCategoryServices, ModelCategoryServices>();
builder.Services.AddScoped<ISizeCategoryServices, SizeCategoryServices>();
builder.Services.AddScoped<IProsthesisCategoryServices, ProsthesisCategoryServices>();
builder.Services.AddScoped<ISlimmingBeltCategoryServices, SlimmingBeltCategoryServices>();
builder.Services.AddScoped<ISurgicalBraCategoryServices, SurgicalBraCategoryServices>();
builder.Services.AddScoped<IOstomyCategoryServices, OstomyCategoryServices>();
builder.Services.AddScoped<IUrostomBagCategoryServices, UrostomBagCategoryServices>();
builder.Services.AddScoped<IUrostomBagSizeServices, UrostomBagSizeServices>();
builder.Services.AddScoped<IOstomyPowderSizeServices, OstomyPowderSizeServices>();
builder.Services.AddScoped<IGlovesSizeServices, GlovesSizeServices>();
builder.Services.AddScoped<ILatexCategoryServices, LatexCategoryServices>();
builder.Services.AddScoped<ICountryCategoryServices, CountryCategoryServices>();
builder.Services.AddScoped<ITypeCategoryServices, TypeCategoryServices>();
builder.Services.AddScoped<IPaperChannelServices, PaperChannelServices>();
builder.Services.AddScoped<IPaperDimensionServices, PaperDimensionServices>();
builder.Services.AddScoped<IAbslangTypeServices, AbslangTypeServices>();
builder.Services.AddScoped<INumberCategoryServices, NumberCategoryServices>();
builder.Services.AddScoped<IEpiduralNeedleSizeServices, EpiduralNeedleSizeServices>();
builder.Services.AddScoped<IMollageCategoryServices, MollageCategoryServices>();

#endregion

#region ShoppingCart


builder.Services.AddScoped<IShoppingCartScaleServices, ShoppingCartScaleServices>();
builder.Services.AddScoped<IShoppingCartPressureServices, ShoppingCartPressureServices>();
builder.Services.AddScoped<IShoppingCartThermometerServices, ShoppingCartThermometerServices>();
builder.Services.AddScoped<IShoppingCartBloodSugarServices , ShoppingCartBloodSugarServices>();
builder.Services.AddScoped<IShoppingCartOptometryServices, ShoppingCartOptometryServices>();
builder.Services.AddScoped<IShoppingCartOxygenGeneratorServices, ShoppingCartOxygenGeneratorServices>();
builder.Services.AddScoped<IShoppingCartFumigationServices, ShoppingCartFumigationServices>();
builder.Services.AddScoped<IShoppingCartPurificationServices, ShoppingCartPurificationServices>();
builder.Services.AddScoped<IShoppingCartWheelchairServices, ShoppingCartWheelchairServices>();
builder.Services.AddScoped<IShoppingCartPhysiotherapyServices, ShoppingCartPhysiotherapieservices>();
builder.Services.AddScoped<IShoppingCartTioletServices, ShoppingCartTioletServices>();
builder.Services.AddScoped<IShoppingCartLiftServices, ShoppingCartLiftServices>();
builder.Services.AddScoped<IShoppingCartTrollyServices, ShoppingCartTrollyServices>();
builder.Services.AddScoped<IShoppingCartBedServices, ShoppingCartBedServices>();
builder.Services.AddScoped<IShoppingCartDentalMollageServices, ShoppingCartDentalMollageServices>();
builder.Services.AddScoped<IShoppingCartEyeMollageServices, ShoppingCartEyeMollageServices>();
builder.Services.AddScoped<IShoppingCartMollageBreathingServices, ShoppingCartMollageBreathingServices>();
builder.Services.AddScoped<IShoppingCartMuscleMollageServices, ShoppingCartMuscleMollageServices>();
builder.Services.AddScoped<IShoppingCartMassageServices, ShoppingCartMassageServices>();
builder.Services.AddScoped<IShoppingCartProsthesiseServices, ShoppingCartProsthesiseServices>();
builder.Services.AddScoped<IShoppingCartMicroneedlingPenServices, ShoppingCartMicroneedlingPenServices>();
builder.Services.AddScoped<IShoppingCartSlimmingBeltsServices, ShoppingCartSlimmingBeltsServices>();
builder.Services.AddScoped<IShoppingCartGenSurgerieServices, ShoppingCartGenSurgerieServices>();
builder.Services.AddScoped<IShoppingCartSurgicalBraServices, ShoppingCartSurgicalBraServices>();
builder.Services.AddScoped<IShoppingCartOstomyPasteServices, ShoppingCartOstomyPasteServices>();
builder.Services.AddScoped<IShoppingCartSutureThreadServices, ShoppingCartSutureThreadServices>();
builder.Services.AddScoped<IShoppingCartOstomyPowderServices, ShoppingCartOstomyPowderServices>();
builder.Services.AddScoped<IShoppingCartUrostomBagServices, ShoppingCartUrostomBagServices>();
builder.Services.AddScoped<IShoppingCartGloveServices, ShoppingCartGloveServices>();
builder.Services.AddScoped<IShoppingCartHandSanitizerServices, ShoppingCartHandSanitizerServices>();
builder.Services.AddScoped<IShoppingCartLatexServices, ShoppingCartLatexServices>();
builder.Services.AddScoped<IShoppingCartNitrileServices, ShoppingCartNitrileServices>();
builder.Services.AddScoped<IShoppingCartSurfaceServices, ShoppingCartSurfaceServices>();
builder.Services.AddScoped<IShoppingCartWashingSetServices, ShoppingCartWashingSetServices>();
builder.Services.AddScoped<IShoppingCartAbslangServices, ShoppingCartAbslangServices>();
builder.Services.AddScoped<IShoppingCartNasalTamponServices, ShoppingCartNasalTamponServices>();
builder.Services.AddScoped<IShoppingCartEpiduralNeedleServices, ShoppingCartEpiduralNeedleServices>();
builder.Services.AddScoped<IShoppingCartAcupunctureNeedleServices, ShoppingCartAcupunctureNeedleServices>();

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

app.Run();
