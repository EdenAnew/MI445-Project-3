using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System.Threading.Tasks;

// Adapted from https://discussions.unity.com/t/introducing-asynchronous-programming-in-unity/1693772
public class StartOnlineServices : MonoBehaviour
{
    private static Task systemsStarted;
    async public static Task StartSystems()
    {
        // If no one has started it yet
        if(systemsStarted == null)
            systemsStarted = StartSystemsLogic();

        // Wait either way
        await systemsStarted;
    }

    private static async Task StartSystemsLogic()
    {
        if (UnityServices.Instance.State != ServicesInitializationState.Initialized && UnityServices.Instance.State != ServicesInitializationState.Initializing)
            await UnityServices.InitializeAsync();

        // GRAHHHHHHHHHHHHHHHHHHHH!!!!!!!!!!
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            try
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }
            catch
            {
                // Already signing in
            }
        }
    }
}
