using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Authentication;

public static class UnityServicesManager
{
    private static Task initializationTask;

    public static Task InitializeAsync()
    {
        if (initializationTask == null ||
            initializationTask.IsFaulted ||
            initializationTask.IsCanceled)
        {
            initializationTask = InitializeInternal();
        }

        return initializationTask;
    }

    private static async Task InitializeInternal()
    {
        if (UnityServices.State !=
            ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance
                .SignInAnonymouslyAsync();
        }
    }
}