using System;
using UnityEngine;

public class PlayerHealth : Health
{
    [SerializeField] int recovery = 1;
    [SerializeField] float recoveryTime = 6f;
    [SerializeField] GameObject globalVolume;
    private float lastDamageTime;
    public static event Action<float> OnHealthUpdated;
    private void Start()
    {
        base.Start();
        UpdateHealthUI();
        InvokeRepeating(nameof(HealthRecovery), recoveryTime, recoveryTime);
    }

    void Update()
    {
        
    }
    void UpdateHealthUI()
    {
        if (OnHealthUpdated != null)
        {
            OnHealthUpdated.Invoke(curHealth);
        }
    }
    void HealthRecovery()
    {
        if (curHealth < maxHealth && Time.time-lastDamageTime>6)
        {
            curHealth += recovery;
        }
        if (curHealth > maxHealth / 2)
        {
            PostProcessController.Instance.SetVignetteState(false);
        }
        UpdateHealthUI();
    }
    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        UpdateHealthUI();
        lastDamageTime = Time.time;
        if (curHealth <= maxHealth / 2)
        {
            PostProcessController.Instance.SetVignetteState(true);
        }
        
    }
    public void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Fire"))
        {
            TakeDamage(10);
        }
    }
}
