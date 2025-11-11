using demon.Entity;

namespace Repository
{
    public interface IDepartementRepository
    {
        void AddDepartement(Departement departement);
        Departement? GetDepartementById(int id);
        List<Departement> GetAllDepartements();
        
    }
    
}