using DataBaseLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using ImplementationLayer.UnitOfWork;
using RT_Solution.Model;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace RT_Solution.Controllers
{
    public class RoleApiController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;

        public RoleApiController(IUnitOfWork unitOfWork, IWebHostEnvironment hostEnvironment)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _hostEnvironment = hostEnvironment;
        }

        public IActionResult Roles()
        {
            return View();
        }

        public IActionResult Menus()
        {
            return View();
        }

        public IActionResult AssignMenus()
        {
            return View();
        }

        public async Task<IActionResult> Users()
        {
            var data = await _unitOfWork.Users.GetAllAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> UserForm(int? id)
        {
            ViewBag.Roles = await _unitOfWork.Roles.GetAllAsync();
            ViewBag.Companies = await _unitOfWork.Companies.GetAllAsync() ?? new List<Company>();
            ViewBag.Shops = await _unitOfWork.Shops.GetAllAsync() ?? new List<Shop>();

            if (id.HasValue && id > 0)
            {
                var data = await _unitOfWork.Users.GetByIdAsync(id.Value);
                if (data == null) return NotFound();
                return View(data);
            }
            return View(new User { IsActive = true, CreatedAt = DateTime.UtcNow });
        }

        public IActionResult AssignUserMenus()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _unitOfWork.Roles.GetAllAsync();
            return Ok(roles);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] Role model)
        {
            if (string.IsNullOrEmpty(model.RoleName)) return BadRequest("Role Name is required.");

            var exists = await _unitOfWork.Roles.AnyAsync(r => r.RoleName == model.RoleName);
            if (exists) return BadRequest("Role already exists.");

            model.CreatedAt = DateTime.UtcNow;
            model.IsActive = true;
            await _unitOfWork.Roles.AddAsync(model);
            await _unitOfWork.SaveChangesAsync();

            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetMenus()
        {
            var menus = await _unitOfWork.Menus.GetAllAsync();
            return Ok(menus);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenu([FromBody] Menu model)
        {
            if (string.IsNullOrEmpty(model.MenuName)) return BadRequest("Menu Name is required.");

            model.IsActive = true;
            await _unitOfWork.Menus.AddAsync(model);
            await _unitOfWork.SaveChangesAsync();

            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMenu([FromBody] Menu model)
        {
            var menu = await _unitOfWork.Menus.GetByIdAsync(model.MenuId);
            if (menu == null) return NotFound();

            menu.MenuName = model.MenuName;
            menu.ControllerName = model.ControllerName;
            menu.ActionName = model.ActionName;
            menu.Icon = model.Icon;
            menu.ParentMenuId = model.ParentMenuId;
            menu.DisplayOrder = model.DisplayOrder;
            
            _unitOfWork.Menus.Update(menu);
            await _unitOfWork.SaveChangesAsync();

            return Ok(menu);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var menu = await _unitOfWork.Menus.GetByIdAsync(id);
            if (menu == null) return NotFound();

            _unitOfWork.Menus.Remove(menu);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetMenusForRole(int roleId)
        {
            var allMenus = await _unitOfWork.Menus.GetAllAsync();
            var roleMenus = await _unitOfWork.RoleMenus.FindAsync(rm => rm.RoleId == roleId);

            var result = allMenus.Select(m => new
            {
                m.MenuId,
                m.MenuName,
                m.ParentMenuId,
                m.DisplayOrder,
                RoleMenuId = roleMenus.FirstOrDefault(rm => rm.MenuId == m.MenuId)?.RoleMenuId ?? 0,
                CanView = roleMenus.FirstOrDefault(rm => rm.MenuId == m.MenuId)?.CanView ?? false,
                CanAdd = roleMenus.FirstOrDefault(rm => rm.MenuId == m.MenuId)?.CanAdd ?? false,
                CanEdit = roleMenus.FirstOrDefault(rm => rm.MenuId == m.MenuId)?.CanEdit ?? false,
                CanDelete = roleMenus.FirstOrDefault(rm => rm.MenuId == m.MenuId)?.CanDelete ?? false
            }).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveRoleMenus(int roleId, [FromBody] List<RoleMenuDto> menus)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(roleId);
            if (role == null) return NotFound("Role not found");

            var existingRoleMenus = await _unitOfWork.RoleMenus.FindAsync(rm => rm.RoleId == roleId);
            _unitOfWork.RoleMenus.RemoveRange(existingRoleMenus);
            
            foreach (var item in menus)
            {
                if (item.CanView || item.CanAdd || item.CanEdit || item.CanDelete)
                {
                    await _unitOfWork.RoleMenus.AddAsync(new RoleMenu
                    {
                        RoleId = roleId,
                        MenuId = item.MenuId,
                        CanView = item.CanView,
                        CanAdd = item.CanAdd,
                        CanEdit = item.CanEdit,
                        CanDelete = item.CanDelete
                    });
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpsertUser(User model, IFormFile? profileImageFile)
        {
            if (!string.IsNullOrEmpty(model.Username))
            {
                if (profileImageFile != null)
                {
                    model.ProfileImage = await SaveResizedImage(profileImageFile, @"uploads\profiles", model.ProfileImage);
                }

                // Ensure Role name is updated based on RoleId
                if (model.RoleId.HasValue)
                {
                    var role = await _unitOfWork.Roles.GetByIdAsync(model.RoleId.Value);
                    if (role != null) model.Role = role.RoleName;
                }

                model.UpdatedAt = DateTime.UtcNow;
                if (model.UserId > 0)
                {
                    _unitOfWork.Users.Update(model);
                }
                else
                {
                    model.CreatedAt = DateTime.UtcNow;
                    await _unitOfWork.Users.AddAsync(model);
                }
                await _unitOfWork.SaveChangesAsync();
                return RedirectToAction(nameof(Users));
            }
            ViewBag.Roles = await _unitOfWork.Roles.GetAllAsync();
            ViewBag.Companies = await _unitOfWork.Companies.GetAllAsync() ?? new List<Company>();
            ViewBag.Shops = await _unitOfWork.Shops.GetAllAsync() ?? new List<Shop>();
            return View("UserForm", model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var data = await _unitOfWork.Users.GetByIdAsync(id);
                if (data != null)
                {
                    _unitOfWork.Users.Remove(data);
                    await _unitOfWork.SaveChangesAsync();
                    return Json(new { success = true, message = "Deleted successfully" });
                }
                return Json(new { success = false, message = "Not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #region Helpers
        private async Task<string> SaveResizedImage(IFormFile file, string folder, string? oldImage, int width = 500, int height = 500)
        {
            string wwwRootPath = _hostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string path = Path.Combine(wwwRootPath, folder);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            if (!string.IsNullOrEmpty(oldImage))
            {
                var oldPath = Path.Combine(path, oldImage);
                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath);
                }
            }

            using (var image = await Image.LoadAsync(file.OpenReadStream()))
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(width, height),
                    Mode = ResizeMode.Crop
                }));
                await image.SaveAsync(Path.Combine(path, fileName));
            }

            return fileName;
        }
        #endregion

    }
}
