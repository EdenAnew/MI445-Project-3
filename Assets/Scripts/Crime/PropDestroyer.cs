using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropDestroyer : MonoBehaviour
{
    [SerializeField] private Scorable scoringComponentRegular;
    [SerializeField] private Crime crimeComponentRegular;

    [SerializeField] private Scorable scoringComponentMain;
    [SerializeField] private Crime crimeComponentMain;

    string descriptionText = "Potentially unused for now.";

    public string DescriptionText
    {
        get { return descriptionText; }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent<Throwable>(out Throwable throwable) && !throwable.IsHeld())
        {
            if (other.gameObject.TryGetComponent<Crime>(out Crime crime) && crime.CrimeInfo.main)
            {
                scoringComponentMain.Score();
                crimeComponentMain.CommitCrime();
            }
            else
            {
                scoringComponentRegular.Score();
                crimeComponentRegular.CommitCrime();
            }

            Destroy(other.gameObject);
        }
    }
}
