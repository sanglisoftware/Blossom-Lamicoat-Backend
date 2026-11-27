using System.Text;
using Api.API.EndPoints.Inventory;
using Api.Application.Interfaces;
using Api.Application.Services;
using Api.Infrastructure.Repositories;
using Api.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Api;
using Api.Infrastructure.Repositories.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "Enter your JWT token like: **Bearer &lt;your token&gt;**",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme,
        },
    };

    c.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { jwtSecurityScheme, Array.Empty<string>() } });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISizeRepository, SizeRepository>();
builder.Services.AddScoped<ISizeService, SizeService>();

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IProductNutritionRepository, ProductNutritionRepository>();
builder.Services.AddScoped<INutritionService, NutritionService>();
builder.Services.AddScoped<IShopRepository, ShopRepository>();
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<ISliderRepository, SliderRepository>();
builder.Services.AddScoped<ISliderService, SliderService>();
builder.Services.AddScoped<IGalleryFilterRepository, GalleryFilterRepository>();
builder.Services.AddScoped<IGalleryFilterService, GalleryFilterService>();
builder.Services.AddScoped<IGalleryRepository, GalleryRepository>();
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<IEnquiryRepository, EnquiryRepository>();
builder.Services.AddScoped<IEnquiryService, EnquiryService>();
builder.Services.AddScoped<IChemicalRepository, ChemicalRepository>();
builder.Services.AddScoped<IChemicalService, ChemicalService>();
builder.Services.AddScoped<IGradeRepository, GradeRepository>();
builder.Services.AddScoped<IGradeService, GradeService>();
builder.Services.AddScoped<IColourRepository, ColourRepository>();
builder.Services.AddScoped<IColourService, ColourService>();
builder.Services.AddScoped<IUnitOfMeasurementRepository, UnitOfMeasurementRepository>();
builder.Services.AddScoped<IUnitOfMeasurementService, UnitOfMeasurementService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IGramageRepository, GramageRepository>();
builder.Services.AddScoped<IGramageService, GramageService>();
builder.Services.AddScoped<IWidthRepository, WidthRepository>();
builder.Services.AddScoped<IWidthService, WidthService>();
builder.Services.AddScoped<IPVCproductListRepository, PVCproductListRepository>();
builder.Services.AddScoped<IPVCproductListService, PVCproductListService>();
builder.Services.AddScoped<IFGramageRepository, FGramageRepository>();
builder.Services.AddScoped<IFGramageService, FGramageService>();
builder.Services.AddScoped<IFproductListRepository, FproductListRepository>();
builder.Services.AddScoped<IFproductListService, FproductListService>();
builder.Services.AddScoped<IQualityRepository, QualityRepository>();
builder.Services.AddScoped<IQualityService, QualityService>();
builder.Services.AddScoped<IGSMRepository, GSMRepository>();
builder.Services.AddScoped<IGSMService, GSMService>();
builder.Services.AddScoped<IFinalProductRepository, FinalProductRepository>();
builder.Services.AddScoped<IFinalProductService, FinalProductService>();
builder.Services.AddScoped<IFormulaMasterRepository, FormulaMasterRepository>();
builder.Services.AddScoped<IFormulaMasterService, FormulaMasterService>();
builder.Services.AddScoped<IFormulaChemicalTransactionRepository, FormulaChemicalTransactionRepository>();
builder.Services.AddScoped<IFormulaChemicalTransactionService, FormulaChemicalTransactionService>();
builder.Services.AddScoped<IChemicalInwardRepository, ChemicalInwardRepository>();
builder.Services.AddScoped<IChemicalInwardService, ChemicalInwardService>();
builder.Services.AddScoped<IPVCInwardRepository, PVCInwardRepository>();
builder.Services.AddScoped<IPVCInwardService, PVCInwardService>();
builder.Services.AddScoped<IFabricInwardRepository, FabricInwardRepository>();
builder.Services.AddScoped<IFabricInwardService, FabricInwardService>();

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer",
        options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            };
        }
    );

builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ISalaryRepository, SalaryRepository>();
builder.Services.AddScoped<ISalaryService, SalaryService>();
builder.Services.AddScoped<IMixtureFormRepository, MixtureFormRepository>();
builder.Services.AddScoped<IMixtureFormService, MixtureFormService>();
builder.Services.AddScoped<IInspectionFormRepository, InspectionFormRepository>();
builder.Services.AddScoped<IInspectionFormService, InspectionFormService>();
builder.Services.AddScoped<ILaminationFormRepository, LaminationFormRepository>();
builder.Services.AddScoped<ILaminationFormService, LaminationFormService>();
builder.Services.AddScoped<IClothRollingFormRepository, ClothRollingFormRepository>();
builder.Services.AddScoped<IClothRollingFormService, ClothRollingFormService>();
builder.Services.AddScoped<INewsRepository, NewsRepository>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => { policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod(); });
});

// Program.cs
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});

var app = builder.Build();
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var scriptNames = new[]
    {
        "create_m_mixtureform.sql",
        "create_m_inspectionform.sql",
        "create_m_sales_invoice.sql",
        "alter_m_inspectionform_drop_inspectorname_rollno.sql",
        "alter_m_inspectionform_roll_process.sql",
        "seed_inspection_grades.sql",
        "create_m_laminationform.sql",
        "create_m_clothrollingform.sql",
        "alter_m_clothrollingform_add_stock_fields.sql",
        "create_m_fabric_stock_return.sql",
        "reset_cloth_rolling_data_once.sql",
        "reset_chemical_formulas_once.sql",
        "alter_m_laminationform_add_clothrollingform_id.sql",
        "alter_m_laminationform_process_fields.sql",
        "alter_m_formula_master_add_mixture_name.sql",
        "alter_m_formula_chemical_transaction_add_mixture_name.sql",
        "alter_m_mixtureform_add_mixture_name.sql",
        "alter_m_chemical_inword_add_attached_file.sql",
        "create_m_unit_of_measurement.sql",
        "alter_m_chemical_inword_add_unit_of_measurement.sql",
        "seed_unit_of_measurement_menu.sql",
        "create_m_chemical_stock_return.sql",
        "seed_stock_management_menu.sql",
        "remove_chemical_inward_menu.sql",
        "alter_m_pvc_inward_batch_no_to_text.sql",
        "remove_separate_pvc_inward_menu.sql",
        "alter_m_pvc_inward_add_dimensions.sql",
        "alter_m_pvc_inward_remove_qty_mtr_and_width.sql",
        "alter_m_fabric_inward_add_dimensions.sql",
        "alter_m_fabric_inward_batch_no_to_text.sql",
        "alter_m_fabric_inward_add_attached_file.sql",
    };

    foreach (var scriptName in scriptNames)
    {
        var scriptPath = Path.Combine(
            app.Environment.ContentRootPath,
            "Infrastructure",
            "Data",
            "Scripts",
            scriptName
        );

        if (File.Exists(scriptPath))
        {
            var sql = File.ReadAllText(scriptPath);
            if (!string.IsNullOrWhiteSpace(sql))
            {
                dbContext.Database.ExecuteSqlRaw(sql);
            }
        }
    }
}

app.UseHttpsRedirection();
app.UseAuthentication(); // JWT
app.UseAuthorization(); // Role-based
app.UseStaticFiles(); // To serve from wwwroot

app.MapFallbackToFile("/index.html");

// Your custom APIs
app.MapCategoryEndpoints();
app.MapSliderEndpoints();
app.MapAuthEndpoints();
app.MapSizeEndpoints();
app.MapRoleEndpoints();
app.MapProductEndpoints();
app.MapEmployeeEndpoints();
app.MapSalaryEndpoints();
app.MapMixtureFormEndpoints();
app.MapLaminationFormEndpoints();
app.MapClothRollingFormEndpoints();
app.MapNewsEndpoints();
app.MapMenuEndpoints();
app.MapNutritionEndpoints();
app.MapShopEndpoints();
app.MapGalleryFilterEndpoints();
app.MapGalleryEndpoints();
app.MapEnquiryEndpoints();
app.MapChemicalEndpoints();
app.MapGradeEndpoints();
app.MapColourEndpoints();
app.MapUnitOfMeasurementEndpoints();
app.MapCustomerEndpoints();
app.MapSupplierEndpoints();
app.MapGramageEndpoints();
app.MapWidthEndpoints();
app.MapPVCproductListEndpoints();
app.MapFGramageEndpoints();
app.MapFproductListEndpoints();
app.MapQualityEndpoints();
app.MapGSMEndpoints();
app.MapFinalProductEndpoints();
app.MapFormulaMasterEndpoints();
app.MapFormulaChemicalTransactionEndpoints();
app.MapChemicalInwardEndpoints();
app.MapPVCInwardEndpoints();
app.MapFabricInwardEndpoints();
app.MapInspectionFormEndpoints();
app.MapSalesInvoiceEndpoints();
app.MapStockManagementEndpoints();













app.MapGet(
    "/admin-data",
    [Authorize(Roles = "Admin")]
() =>
    {
        return Results.Ok("Welcome Admin");
    }
);
app.UseCors("AllowAll");

app.Run();
