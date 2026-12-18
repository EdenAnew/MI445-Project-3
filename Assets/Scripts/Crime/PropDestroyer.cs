using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropDestroyer : MonoBehaviour
{
    static public event System.Action<Vector3> OnDestroyProp;
    static public int valuableCounter = 0;
    static public int valuableGoal = 3;
    
    [SerializeField] private Scorable scoringComponentRegular;
    [SerializeField] private Crime crimeComponentRegular;

    [SerializeField] private Scorable scoringComponentValuable;
    [SerializeField] private Crime crimeComponentValuable;

    [SerializeField] private Scorable scoringComponentMain;
    [SerializeField] private Crime crimeComponentMain;

    string descriptionText = "Potentially unused for now.";

    public string DescriptionText
    {
        get { return descriptionText; }
    }

    private void Start()
    {
        valuableCounter = 0;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.TryGetComponent<Throwable>(out Throwable throwable) && !throwable.IsHeld())
        {
            if (other.gameObject.TryGetComponent<Crime>(out Crime crime) && crime.CrimeInfo.main)
            {
                valuableCounter++;
                if (valuableCounter >= valuableGoal)
                {
                    scoringComponentMain.Score();
                    crimeComponentMain.CommitCrime();
                }
                else
                {
                    scoringComponentValuable.Score();
                    crimeComponentValuable.CommitCrime();
                }
                OnDestroyProp.Invoke(this.gameObject.transform.position);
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
