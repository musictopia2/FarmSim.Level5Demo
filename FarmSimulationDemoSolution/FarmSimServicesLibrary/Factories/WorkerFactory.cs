namespace FarmSimServicesLibrary.Factories;
public class WorkerFactory : IWorkerFactory
{
    WorkerServicesContext IWorkerFactory.GetWorkerServices(FarmKey farm)
    {

        IWorkerRecipes register;
        register = new WorkerRecipeDatabase(farm);
        WorkerServicesContext output = new()
        {
            WorkerRecipes = register,
            WorkerRepository = new WorkerInstanceDatabase(farm)
        };
        return output;
    }
}