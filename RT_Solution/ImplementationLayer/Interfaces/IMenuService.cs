using DataBaseLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ImplementationLayer.Interfaces
{
    public interface IMenuService
    {
        // --- By userId (int) ---
        Task<List<Menu>> GetUserMenusAsync(int userid);
        Task<UserPermissions> GetUserPermissionsAsync(int userid, string controllerName, string actionName);

        // --- By username (string) — used by BaseController from Session ---
        Task<List<Menu>> GetUserMenusByUsernameAsync(string username);
        Task<UserPermissions> GetUserPermissionsByUsernameAsync(int userid, string controllerName, string actionName);
    }
}
