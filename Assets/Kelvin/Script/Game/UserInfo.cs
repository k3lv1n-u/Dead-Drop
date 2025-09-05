using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UserInfo
{
    // Basic info
    public string Username;
    public Sprite Avatar;

    // Progression system
    private int _level = 1;
    private float _experience = 0;
    private float _health;
    private float _stamina;

    // Constants
    private const float BaseHealth = 100f;
    private const float BaseStamina = 50f;
    private const float HealthPerLevel = 20f;
    private const float StaminaPerLevel = 10f;

    // Properties with validation
    public int Level
    {
        get => _level;
        private set
        {
            _level = Mathf.Max(1, value);
            RecalculateStats();
        }
    }

    public float Experience
    {
        get => _experience;
        private set
        {
            _experience = value;
            CheckLevelUp();
        }
    }

    public float Health
    {
        get => _health;
        set => _health = Mathf.Clamp(value, 0, MaxHealth);
    }

    public float Stamina
    {
        get => _stamina;
        set => _stamina = Mathf.Clamp(value, 0, MaxStamina);
    }

    public float MaxHealth => BaseHealth + (Level - 1) * HealthPerLevel;
    public float MaxStamina => BaseStamina + (Level - 1) * StaminaPerLevel;

    // Experience required for each level (scales exponentially)
    public float ExperienceRequiredForNextLevel => 100 * Mathf.Pow(1.2f, Level - 1);

    // Constructor
    public UserInfo(string username, Sprite avatar = null)
    {
        Username = username;
        Avatar = avatar;
        RecalculateStats();
    }

    // Add experience (e.g., from completing missions)
    public void AddExperience(float amount)
    {
        if (amount <= 0) return;
        Experience += amount;
    }

    // Level up logic
    private void CheckLevelUp()
    {
        while (Experience >= ExperienceRequiredForNextLevel && Level < 100)
        {
            Experience -= ExperienceRequiredForNextLevel;
            Level++;
            Debug.Log($"{Username} leveled up to {Level}!");
        }
    }

    // Recalculate stats when level changes
    private void RecalculateStats()
    {
        float healthPercentage = _health / MaxHealth;
        float staminaPercentage = _stamina / MaxStamina;

        _health = MaxHealth * healthPercentage;
        _stamina = MaxStamina * staminaPercentage;
    }

    // Restore health and stamina
    public void RestoreAll()
    {
        Health = MaxHealth;
        Stamina = MaxStamina;
    }

    public override string ToString()
    {
        return $"{Username} (Lvl {Level}) - HP: {Health}/{MaxHealth} | Stamina: {Stamina}/{MaxStamina} | XP: {Experience}/{ExperienceRequiredForNextLevel}";
    }
}