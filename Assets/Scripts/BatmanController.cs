using UnityEngine;

public class BatmanController : MonoBehaviour
{
    public float normalSpeed,
        runSpeed,
        normalStateSpeed,
        normalStateRunSpeed,
        stealthStateSpeed,
        stealthStateRunSpeed,
        alertStateSpeed,
        alertStateRunSpeed;

    private float currentSpeed;

    public enum BatmanState
    {
        Normal,
        Stealth,
        Alert
    }

    public BatmanState currentState = BatmanState.Normal;

    public GameObject batmobile;
    public GameObject batSignalLight;
    public SpriteRenderer[] alertLights;
    public Rigidbody2D rb;
    public Animator animator;
    public AudioSource alarm;
    public GameObject darkImage;

    void Start()
    {
        currentSpeed = normalSpeed;
        SetState(BatmanState.Normal);
    }

    void Update()
    {
        HandleMovement();
        HandleStateInput();
        HandleBatSignal();
        UpdateAlertEffects();
    }

    /// <summary>
    /// مدیریت حرکت بتمن با سرعت
    /// </summary>
    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");


        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            currentSpeed = runSpeed;
        }
        else
        {
            currentSpeed = normalSpeed;
        }

        animator.SetFloat("velocity", Mathf.Abs(moveX));
        Vector3 movement = new Vector3(moveX, rb.linearVelocity.y, 0) * currentSpeed * Time.deltaTime;
        rb.AddForce(movement, ForceMode2D.Force);
    }

    /// <summary>
    /// مدیریت ورودی ‌های تغییر حالت
    /// </summary>
    void HandleStateInput()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            SetState(BatmanController.BatmanState.Stealth);
            if (!darkImage.activeInHierarchy)
            {
                darkImage.SetActive(true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            SetState(BatmanController.BatmanState.Alert);
            if (darkImage.activeInHierarchy)
            {
                darkImage.SetActive(false);
            }
        }
        else if (Input.GetKeyDown(KeyCode.N))
        {
            SetState(BatmanController.BatmanState.Normal);
            if (darkImage.activeInHierarchy)
            {
                darkImage.SetActive(false);
            }
        }
    }

    /// <summary>
    /// تنظیم حالت بتمن و اعمال تغییرات مربوطه
    /// هر حالت سرعت، نور و رفتار متفاوتی دارد
    /// </summary>
    void SetState(BatmanState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case BatmanState.Normal:
                normalSpeed = normalStateSpeed;
                runSpeed = normalStateRunSpeed;
                break;

            case BatmanState.Stealth:
                normalSpeed = stealthStateSpeed;
                runSpeed = stealthStateRunSpeed;
                break;

            case BatmanState.Alert:
                normalSpeed = alertStateSpeed;
                runSpeed = alertStateRunSpeed;
                break;
        }
    }

    /// <summary>
    /// روشن/خاموش کردن بت ‌سیگنال با کلید B
    /// هنگام روشن بودن به آرامی می‌چرخد
    /// </summary>
    void HandleBatSignal()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            batSignalLight.SetActive(!batSignalLight.activeSelf);
        }

        if (batSignalLight.activeSelf)
        {
            batSignalLight.transform.Rotate(0, 0, 20 * Time.deltaTime);
        }
    }

    /// <summary>
    /// مدیریت اسپرایت‌ های نور در حالت هشدار
    /// اسپرایت‌ها به صورت چشمک ‌زن نمایش داده می‌شوند
    /// </summary>
    void UpdateAlertEffects()
    {
        if (currentState == BatmanState.Alert)
        {
            if (alertLights.Length > 0)
            {
                bool lightsOn = Mathf.PingPong(Time.time * 2, 1) > 0.5f;
                if (!alarm.isPlaying)
                {
                    alarm.Play();
                }
                foreach (SpriteRenderer lightSprite in alertLights)
                {
                    lightSprite.enabled = lightsOn;
                }
            }
        }
        else
        {
            if (alarm.isPlaying)
            {
                alarm.Stop();
            }

            foreach (SpriteRenderer lightSprite in alertLights)
            {
                lightSprite.enabled = false;
            }
        }
    }

    /// <summary>
    /// بررسی برخورد با بت‌موبیل
    /// هنگامی که بتمن به بت‌موبیل می‌رسد
    /// </summary>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Batmobile"))
        {
            SwitchToBatmobile();
        }
    }

    /// <summary>
    /// تغییر کنترل از بتمن به بت‌ موبیل
    /// بتمن غیرفعال و بت‌ موبیل فعال می‌شود
    /// </summary>
    void SwitchToBatmobile()
    {
        gameObject.SetActive(false);
        batmobile.SetActive(true);
        BatmobileController controller = batmobile.GetComponent<BatmobileController>();
        controller.enabled = true;
        FindFirstObjectByType<FollowCamera>().target = controller.transform;
    }
}