using demon.Entity;

namespace ServiceEmp
{
    public interface IDepartementService
    {
        void CreateDepartement(Departement departement);
        Departement? FindDepartementById(int id);
        List<Departement> RetrieveAllDepartements();
    }
}