using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataBaseLayer.Services
{
    public class MenuService : IMenuService
    {
        private readonly RetailDbContext _context;

        public MenuService(RetailDbContext context)
        {
            _context = context;
        }

        // ================================================================
        // USERNAME-BASED ENTRY POINTS
        // ================================================================

        public async Task<List<Menu>> GetUserMenusByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return new List<Menu>();

            var user = await _context.Users
                .Include(u => u.RoleNavigation)
                    .ThenInclude(r => r.RoleMenus)
                        .ThenInclude(rm => rm.Menu)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == int.Parse(username));

            if (user?.RoleNavigation == null) return new List<Menu>();

            return user.RoleNavigation.RoleMenus
                .Where(rm => rm.Menu != null && rm.Menu.IsActive == true && rm.CanView == true)
                .Select(rm => rm.Menu)
                .OrderBy(m => m.DisplayOrder)
                .ToList();
        }

        public async Task<UserPermissions> GetUserPermissionsByUsernameAsync(int userid, string controllerName, string actionName)
        {
            if (userid == 0) return UserPermissions.NoAccess;

            var user = await _context.Users
                .Include(u => u.RoleNavigation)
                    .ThenInclude(r => r.RoleMenus)
                        .ThenInclude(rm => rm.Menu)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userid);

            if (user?.RoleNavigation == null) return UserPermissions.NoAccess;

            var roleMenu = user.RoleNavigation.RoleMenus
                .FirstOrDefault(rm => rm.Menu != null && 
                                     string.Equals(rm.Menu.ControllerName, controllerName, System.StringComparison.OrdinalIgnoreCase));

            if (roleMenu == null) return UserPermissions.NoAccess;

            return new UserPermissions
            {
                CanView = roleMenu.CanView == true,
                CanAdd = roleMenu.CanAdd == true,
                CanEdit = roleMenu.CanEdit == true,
                CanDelete = roleMenu.CanDelete == true
            };
        }

        // ================================================================
        // INT USERID-BASED METHODS (Legacy/Compatibility)
        // ================================================================

        public async Task<List<Menu>> GetUserMenusAsync(int userid)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userid);
            return user != null ? await GetUserMenusByUsernameAsync(user.Username) : new List<Menu>();
        }

        public async Task<UserPermissions> GetUserPermissionsAsync(int userid, string controllerName, string actionName)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userid);
            return user != null ? await GetUserPermissionsByUsernameAsync(user.UserId, controllerName, actionName) : UserPermissions.NoAccess;
        }
    }
}
