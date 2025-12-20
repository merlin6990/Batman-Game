using UnityEngine;

public class BatmobileController : MonoBehaviour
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
    public float boostSpeed;
    public BatmanController.BatmanState currentState = BatmanController.BatmanState.Normal;
    public GameObject batSignalLight;
    public SpriteRenderer[] alertLights;
    public Rigidbody2D rb;
    public AudioSource alarm;
    public GameObject darkImage;

    void Start()
    {
        currentSpeed = normalSpeed;
    }

    void Update()
    {
        HandleMovement();
        HandleStateInput();
        HandleBatSignal();
        UpdateAlertEffects();
    }

    /// <summary>
    /// مدیریت حرکت بت‌ موبیل
    /// عملکرد مشابه حرکت بتمن دارد
    /// </summary>
    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            currentSpeed = boostSpeed;
        }
        else
        {
            currentSpeed = normalSpeed;
        }

        Vector3 movement = new Vector3(moveX, rb.linearVelocityY, 0) * currentSpeed * Time.deltaTime;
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
    void SetState(BatmanController.BatmanState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case BatmanController.BatmanState.Normal:
                normalSpeed = normalStateSpeed;
                runSpeed = normalStateRunSpeed;
                break;

            case BatmanController.BatmanState.Stealth:
                normalSpeed = stealthStateSpeed;
                runSpeed = stealthStateRunSpeed;
                break;

            case BatmanController.BatmanState.Alert:
                normalSpeed = alertStateSpeed;
                runSpeed = alertStateRunSpeed;
                break;
        }
    }

    /// <summary>
    /// روشن/خاموش کردن بت سیگنال با کلید B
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
    /// مدیریت اسپرایت ‌های نور در حالت هشدار
    /// اسپرایت ‌ها به صورت چشمک ‌زن نمایش داده می‌شوند
    /// </summary>
    void UpdateAlertEffects()
    {
        if (currentState == BatmanController.BatmanState.Alert)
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
}