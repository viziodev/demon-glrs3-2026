namespace demon.Entity
{
    public enum Role
    {
        MANAGER,
        DEVELOPER,
      
    }
    //sealed pas de heritage
    abstract public class Employe
    {
        private static int compteur = 0;
        //Properties
        public int Id { get; set; }
        public string Name { get; set; }
        public Departement Departement { get; set; }
        public  Role RoleEmp { get; set; }  

        public Employe()
        {
            Id = compteur++;
            Name = "Inconnu";
            Departement = new Departement();
            RoleEmp = Role.DEVELOPER;
        }
    
        public override string ToString()
        {
            return $"Employe [Id={Id}, Name={Name}, Role={RoleEmp}, Departement={Departement}]";
        }

       abstract public void AssigneTache(string tache);

         public void AfficherRole()
        {
            System.Console.WriteLine($"Role de l'employe {Name} est {RoleEmp}");
        }
        


    }
        

    
}