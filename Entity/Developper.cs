namespace demon.Entity
{
    public enum Level
    {
        JUNIOR,
        MID,
        SENIOR
    }
    public class Developper : Employe
    {
        public Level LevelDev { get; set; }
        public Developper() : base()
        {
            //super();
            LevelDev = Level.JUNIOR;
            RoleEmp = Role.DEVELOPER;
        }
        public override string ToString()
        {
            return $"Developper [Id={Id}, Name={Name}, Role={RoleEmp}, Level={LevelDev}, Departement={Departement}]";
        }

        public override void AssigneTache(string tache)
        {
            System.Console.WriteLine($"Developper {Name} travaille sur la tache: {tache}");
        }
    }
}