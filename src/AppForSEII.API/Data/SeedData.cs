using AppForSEII.API.Models;
using Microsoft.AspNetCore.Identity;

namespace AppForSEII.API.Data {
    public class SeedData {
        public static void Initialize(ApplicationDbContext dbContext, IServiceProvider serviceProvider, ILogger logger) {
            List<string> rolesNames = new List<string> { "Administrator", "Employee", "Customer" };

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            try {
                SeedRoles(roleManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the roles in the Database.");
            }

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            try {
                SeedUsers(userManager, rolesNames);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the Users in the Database.");
            }

            try {
                SeedBusinessData(dbContext);
            }
            catch (Exception ex) {
                logger.LogError(ex, "An error occurred seeding the business data in the Database.");
            }
        }

        public static void SeedRoles(RoleManager<IdentityRole> roleManager, List<string> roles) {
            foreach (string roleName in roles) {
                if (!roleManager.RoleExistsAsync(roleName).Result) {
                    IdentityRole role = new IdentityRole();
                    role.Name = roleName;
                    role.NormalizedName = roleName;
                    IdentityResult roleResult = roleManager.CreateAsync(role).Result;
                }
            }
        }

        public static void SeedUsers(UserManager<ApplicationUser> userManager, List<string> roles) {
            if (userManager.FindByNameAsync("elena@uclm.es").Result == null) {
                ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "Password1234%");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    userManager.AddToRoleAsync(user, roles[0]).Wait();
                }
            }

            if (userManager.FindByNameAsync("peter@uclm.es").Result == null) {
                ApplicationUser user = new ApplicationUser("3", "Peter", "Jackson", "peter@uclm.es");
                user.EmailConfirmed = true;

                var result = userManager.CreateAsync(user, "OtherPass12$");
                result.Wait();

                if (result.IsCompletedSuccessfully) {
                    userManager.AddToRoleAsync(user, roles[2]).Wait();
                }
            }
        }

        public static void SeedBusinessData(ApplicationDbContext context) {
            if (!context.Accesorios.Any()) {
                context.Accesorios.AddRange(
                    new Accesorio { 
                        Nombre = "Bobina PLA Rojo",
                        Compatibilidad = "Cualquier impresora FDM",
                        CantidadDisponible = 25,
                        Precio = 19.99m,
                        Categoria = CategoriaAccesorio.Repuestos
                    },
                    new Accesorio {
                        Nombre = "Boquilla Latón 0.4mm",
                        Compatibilidad = "Creality Ender 3",
                        CantidadDisponible = 100,
                        Precio = 4.50m,
                        Categoria = CategoriaAccesorio.Boquillas
                    }
                );
            }

            if (!context.Impresoras3D.Any()) {
                context.Impresoras3D.AddRange(
                    new Impresora3D(
                        "Creality Ender 3",
                        "V2",
                        TipoImpresora.Filamento,
                        "Impresora FDM para filamento PLA/PETG",
                        0.20m,
                        10.00m
                    ),
                    new Impresora3D(
                        "Anycubic Photon Mono",
                        "4K",
                        TipoImpresora.Resina,
                        "Impresora MSLA de alta resolución en resina",
                        0.50m,
                        15.00m
                    ),
                    new Impresora3D(
                        "Formlabs Form 3",
                        "Plus",
                        TipoImpresora.Polimero,
                        "Impresora industrial de polímero avanzado",
                        0.25m,
                        30.00m
                    )
                );
            }

            context.SaveChanges();
        }
    }
}