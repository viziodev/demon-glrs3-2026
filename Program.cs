


using Microsoft.Extensions.DependencyInjection;
using Repository;
using ServiceEmp;
using Views;


//Factory
//IDepartementRepository departementRepository =new DepartementRepository();
//IDepartementService departementService=new DepartementService(departementRepository);
//ConsoleView view =new ConsoleView(departementService);
//view.Run();

//IOC ==> Conteneur Injection de Dependance +Singleton

var ioc = new ServiceCollection();
ioc.AddSingleton<IDepartementRepository, DepartementRepository>();
ioc.AddSingleton<IDepartementService, DepartementService>();
ioc.AddTransient<ConsoleView>();
var services = ioc.BuildServiceProvider();
var view = services.GetRequiredService<ConsoleView>();
view.Run();


