using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerKick : MonoBehaviour
{
    private InputMap inputMap;
    InputAction kickInput;
    Collider kickColl;
    Transform camTransform;

    // Whether or not the kick is kicking
    public bool IsKicking { get { return kicking; } private set { IsKicking = kicking; } }
    private bool kicking = false;

    [Tooltip("How long the kick should stay active")]
    [SerializeField] float kickDuration;
    [Tooltip("How hard the kick should knock stuff back")]
    [SerializeField] float kickForce;
    [Tooltip("Added upward force")]
    [SerializeField] float kickUpwardForce;
    [Tooltip("How long to wait between kicks. This should, at a min, be higher than duration")]
    [SerializeField] float kickCooldown;
    float nextKickTime;
    [Tooltip("This should eventually be replaced by a full animation. For now this is my dev art kick")]
    [SerializeField] GameObject kickAnimGO;
    Animator kickAnim;
    bool kickHit;
    float hitWaitTimer = .08f;

    private void Awake()
    {
        inputMap = new InputMap();
        kickInput = inputMap.Player.Kick;
        kickColl = GetComponent<Collider>();
        kickAnim = kickAnimGO.GetComponent<Animator>();
    }

    private void Start()
    {
        kickColl.enabled = false;
        camTransform = Camera.main.GetComponent<Transform>();
    }

    private void OnEnable()
    {
        kickInput.Enable();
    }

    private void OnDisable()
    {
        kickInput.Disable();
    }

    private void Update()
    {
        if (LevelManager.GameActive && kickInput.WasPressedThisFrame() && Time.time >= nextKickTime)
        {
            StartCoroutine(Kicking());
        }
    }

    IEnumerator Kicking()
    {
        nextKickTime = Time.time + kickCooldown;
        kickColl.enabled = true;
        kickAnimGO.SetActive(true);
        kickAnim.Play("Kick");
        kicking = true;
        yield return new WaitForSeconds(hitWaitTimer);
        if(kickHit) AkUnitySoundEngine.PostEvent("kickHit", gameObject);
        else AkUnitySoundEngine.PostEvent("kickMiss", gameObject);
        kickColl.enabled = false; //We set the Collider inactive after a short delay but leave the GO active a bit longer. This stops you from walking into something w/ a lingering kick
        yield return new WaitForSeconds(kickDuration);
        kickAnimGO.SetActive(false);
        kickHit = false;
        kicking = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<IKickable>(out IKickable kickable)) kickable.Kicked();
        if (!other.TryGetComponent<Rigidbody>(out Rigidbody rb)) return;

        kickHit = true;
        Vector3 dir = (camTransform.forward + kickUpwardForce * Vector3.up).normalized;
        rb.AddForce(dir * kickForce, ForceMode.Impulse);
        if (other.CompareTag("Trashcan") || other.CompareTag("oilbarrel")) AkUnitySoundEngine.PostEvent("TrashCanHit", other.gameObject);
    }
}
