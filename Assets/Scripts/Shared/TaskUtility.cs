using System.Threading.Tasks;

public static class TaskUtility
{
    public static async void Forget(Task task)
    {
        await task;
    }
}
