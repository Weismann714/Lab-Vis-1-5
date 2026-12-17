using System.Collections.Generic;

namespace WpfApp.Model
{
    public class Role
    {
        public int Id { get; set; }
        public string NameRole { get; set; }
        
        public Role()
        {
            this.Persons = new HashSet<Person>();
        }
        
        public virtual ICollection<Person> Persons { get; set; }
    }
}