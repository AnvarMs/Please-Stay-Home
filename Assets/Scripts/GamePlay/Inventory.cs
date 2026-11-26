using System.Collections.Generic;
namespace Stay_Home
{
    public class Inventory
    {
        readonly HashSet<string> items = new();
        public void Add(string id) => items.Add(id);
        public bool Has(string id) => items.Contains(id);
    }
}