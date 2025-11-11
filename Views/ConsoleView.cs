using demon.Entity;
using ServiceEmp;

namespace Views
{
     public class ConsoleView
    {
       private readonly IDepartementService _departementService;
        public ConsoleView(IDepartementService departementService)
        {
            this._departementService=departementService;
        }

        public void Run(){
           while (true)
           {
                Console.WriteLine("1-Ajouter un Departement");
                Console.WriteLine("2-Liste des  Departements");
                Console.WriteLine("3-Ajouter un Employe");
                Console.WriteLine("4-Liste Tous les  Employes ");
                Console.WriteLine("5-Liste  les  Employes d'un departement ");
                Console.WriteLine("6-Quitter");
                Console.WriteLine("Faites votre choix");
              var choix =Console.ReadLine();
              switch (choix)
              {
                case "1":
                  var dept=CreateDepartement();
                  this._departementService.CreateDepartement(dept);
                  break;
                case "2":
                    var depts=this._departementService.RetrieveAllDepartements();
                    foreach (var item in depts)
                    {
                         Console.WriteLine(item) ;
                    }
                  break;

                 case "6":
                 return;
                 default:
                 Console.WriteLine("Veillez Faire un bon Choix");
                 break;
              }

           }
        }

        private Departement CreateDepartement(){
           string name;
            do
            {
               Console.WriteLine("Entrer le nom");
               name =Console.ReadLine()??string.Empty;  
            } while (name.Length==0);
            return new Departement(){
                       Name=name
            };  

        }
    }
}