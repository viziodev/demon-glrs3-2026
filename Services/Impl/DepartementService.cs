using demon.Entity;
using Repository;

namespace ServiceEmp
{
    public class DepartementService : IDepartementService
    {
        private readonly IDepartementRepository _departementRepository;

        public DepartementService(IDepartementRepository departementRepository)
        {
            _departementRepository = departementRepository;
        }
        public void CreateDepartement(Departement departement)
        {
            _departementRepository.AddDepartement(departement);
        }

        public Departement? FindDepartementById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Departement> RetrieveAllDepartements()
        {
            return _departementRepository.GetAllDepartements();
        }
    }

}