using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskAPI.Core.User
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Initialize to avoid null mapping issues
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
    }
}
