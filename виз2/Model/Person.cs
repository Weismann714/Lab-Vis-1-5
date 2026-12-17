using System;

namespace WpfApp.Model
{
    public class Person
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Birthday { get; set; } // Changed to string

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, string birthday)
        {
            this.Id = id;
            this.RoleId = roleId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Birthday = birthday;
        }

        public Person CopyFromPersonDpo(PersonDpo personDpo)
        {
            return new Person
            {
                Id = personDpo.Id,
                FirstName = personDpo.FirstName,
                LastName = personDpo.LastName,
                Birthday = personDpo.Birthday
            };
        }
    }
}