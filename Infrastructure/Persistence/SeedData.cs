using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public static class SeedData
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // Database migration tətbiq et
            await context.Database.MigrateAsync();

            // 1) Permissions
            if (!await context.Permissions.AnyAsync())
            {
                var permissions = new List<PermissionEntity>
                {
                    new PermissionEntity { Name = "user.view", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "user.create", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "user.update", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "user.delete", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "role.view", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "role.create", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "role.update", Status = StatusEnum.Active },
                    new PermissionEntity { Name = "role.delete", Status = StatusEnum.Active }
                };

                await context.Permissions.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }

            // 2) Super Admin Role
            var superAdminRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "super_admin");

            if (superAdminRole == null)
            {
                superAdminRole = new RoleEntity
                {
                    Name = "super_admin",
                    Status = StatusEnum.Active
                };
                await context.Roles.AddAsync(superAdminRole);
                await context.SaveChangesAsync();

                // RolePermissions bağlama (super_admin bütün permissions)
                var allPermissions = await context.Permissions.ToListAsync();
                foreach (var permission in allPermissions)
                {
                    superAdminRole.RolePermissions.Add(new RolePermissionEntity
                    {
                        RoleId = superAdminRole.Id,
                        PermissionId = permission.Id
                    });
                }
                await context.SaveChangesAsync();
            }

            // 3) Super Admin User
            var superAdmin = await context.Users
                .FirstOrDefaultAsync(u => u.Username == "superadmin");

            if (superAdmin == null)
            {
                superAdmin = new UserEntity
                {
                    Username = "superadmin",
                    Name = "Super",
                    Surname = "Admin",
                    Email = "superadmin@tms.com",
                    Phone = "+0000000000",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Super123!"),
                    Status = StatusEnum.Active
                };
                await context.Users.AddAsync(superAdmin);
                await context.SaveChangesAsync();
            }

            // 4) UserRole bağlama
            var userRoleExists = await context.UserRoles
                .AnyAsync(ur => ur.UserId == superAdmin.Id && ur.RoleId == superAdminRole.Id);

            if (!userRoleExists)
            {
                await context.UserRoles.AddAsync(new UserRoleEntity
                {
                    UserId = superAdmin.Id,
                    RoleId = superAdminRole.Id
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
