using demon.Entity;

namespace Repository
{
    public class DepartementRepository : IDepartementRepository
    {
        private List<Departement> departements = new List<Departement>();
        public void AddDepartement(Departement departement)
        {
            departements.Add(departement);
        }

        public List<Departement> GetAllDepartements()
        {
            return departements;
        }

        public Departement? GetDepartementById(int id)
        {
            foreach (var dept in departements)
            {
                if (dept.Id == id)
                {
                    return dept;
                }
            }
            return null;
           
        }
    }
    
}