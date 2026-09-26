namespace DataBaseLayer.Models
{
    /// <summary>
    /// Holds the resolved CRUD permissions for the current user on a specific page/menu.
    /// </summary>
    public class UserPermissions
    {
        public bool CanView { get; set; }
        public bool CanAdd { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        /// <summary>
        /// Returns a fully-granted permission set (for admin fallback or unenforced pages).
        /// </summary>
        public static UserPermissions FullAccess => new UserPermissions
        {
            CanView = true,
            CanAdd = true,
            CanEdit = true,
            CanDelete = true
        };

        /// <summary>
        /// Returns a view-only permission set.
        /// </summary>
        public static UserPermissions ViewOnly => new UserPermissions
        {
            CanView = true,
            CanAdd = false,
            CanEdit = false,
            CanDelete = false
        };

        /// <summary>
        /// Returns a no-access permission set.
        /// </summary>
        public static UserPermissions NoAccess => new UserPermissions();
    }
}
