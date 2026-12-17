using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System.Threading.Tasks;
using TMPro;

public class NameSetter : MonoBehaviour
{
    [Tooltip("The name setter panel")]
    public GameObject nameSetterPanel;

    [Tooltip("The text with name rules")]
    public TextMeshProUGUI rulesText;

    [Tooltip("The max number of characters a name can have.")]
    public int maxNameCharacters = 8;

    private string playerPrefsNameString = "PlayerName";

    public static event System.Action OnNameChange;

    // Start is called before the first frame update
    void Start()
    {
        if(PlayerPrefs.HasKey(playerPrefsNameString))
        {
            SetupUsername();
        }
        else
        {
            nameSetterPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Sets the name of the user according to the rules.
    /// </summary>
    /// <param name="name">The name passed</param>
    public void SetName(string name)
    {
        Debug.Log(name);
        if(name.Length <= maxNameCharacters && !string.IsNullOrEmpty(name))
        {
            PlayerPrefs.SetString(playerPrefsNameString, name);
            nameSetterPanel.SetActive(false);
            SetupUsername();
        }
        else
        {
            StartCoroutine(nameof(SetTextRedTemporarily));
        }
    }

    /// <summary>
    /// Operator overload
    /// </summary>
    /// <param name="text">A text component</param>
    public void SetName(TextMeshProUGUI text)
    {
        SetName(text.text);
    }

   /// <summary>
   /// Sets up username in unity services
   /// </summary>
    async void SetupUsername()
    {
        await StartOnlineServices.StartSystems();
        await AuthenticationService.Instance.UpdatePlayerNameAsync(PlayerPrefs.GetString(playerPrefsNameString));

        OnNameChange?.Invoke();
    }

    IEnumerator SetTextRedTemporarily()
    {
        Color originalColor = rulesText.color;
        rulesText.color = Color.red;
        yield return new WaitForSeconds(2f);
        rulesText.color = originalColor;
    }
}
