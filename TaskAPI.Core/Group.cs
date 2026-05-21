// PSEUDOCODE / PLAN:
// 1. The compiler error CS0234 ("TaskAPI.Core.Group" not found) usually means the actual `Group` class file
//    does not use the `TaskAPI.Core.Group` namespace. Fix: ensure the `Group` class is declared in that namespace.
// 2. Update the namespace in your existing `group.cs` (or merge its contents) so it reads `namespace TaskAPI.Core.Group`.
// 3. Keep all existing members of your real `Group` class — below is a minimal, safe representation that matches
//    what `TaskDbContext` expects (Id, Name, navigation collection `UserGroups`). If your real file has more members,
//    replace only the namespace line and keep the original members.
// 4. For the duplicate `TaskDbContext` errors (CS0101 / CS0111): search the project for any other declarations of
//    `TaskDbContext` and remove or rename the duplicate. Only one class with that name may exist in
//    `TaskAPI.DataAccess.Repository` (or move one to a different namespace).
// 5. Rebuild after fixing the namespace and removing/renaming duplicates.
//
// IMPLEMENTATION:
// Replace the contents of your existing `group.cs` with this file's contents or simply change the namespace
// of the existing file to `TaskAPI.Core.Group`. Do NOT keep two `TaskDbContext` declarations in the same namespace.

using System.Collections.Generic;

namespace TaskAPI.Core.Group
{
    public class Group
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        // Navigation property used by TaskDbContext configuration.
        // If `UserGroup` is defined in another namespace, ensure that file's namespace is correct
        // or add a using for that namespace here.
        public ICollection<UserGroup>? UserGroups { get; set; }
    }
}