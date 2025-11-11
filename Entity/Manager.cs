
namespace demon.Entity
{
    public class Manager: Employe
    {
        public Manager() : base()
        {

            RoleEmp = Role.MANAGER;
        }

        public override void AssigneTache(string tache)
        {
            System.Console.WriteLine($"Manager {Name} assigne la tache: {tache}");
        }

        public override string ToString()
        {
            return $"Manager [Id={Id}, Name={Name}, Role={RoleEmp}, Departement={Departement}]";
        }
    }
}