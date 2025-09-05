using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UserUI : MonoBehaviour
{
    [Header("User Info")]
    public Text usernameText;
    public Image avatarImage;
    public Text levelText;
    public Slider experienceSlider;
    public Text experienceText;

    [Header("Health & Stamina")]
    public Slider healthSlider;
    public Slider staminaSlider;
    public Text healthText;
    public Text staminaText;

    [Header("Mission Complete")]
    public GameObject missionCompletePanel;
    public Text xpRewardText;

    private UserInfo _currentUser;

    public void Initialize(UserInfo user)
    {
        _currentUser = user;
        UpdateUI();
    }

    private void UpdateUI()
    {
        // Basic info
        usernameText.text = _currentUser.Username;
        avatarImage.sprite = _currentUser.Avatar;
        levelText.text = $"{_currentUser.Level}";

        // Experience
        float xpProgress = _currentUser.Experience / _currentUser.ExperienceRequiredForNextLevel;
        experienceSlider.value = xpProgress;
        experienceText.text = $"{_currentUser.Experience:F0}/{_currentUser.ExperienceRequiredForNextLevel:F0} XP";

        // Health
        //healthSlider.value = _currentUser.Health / _currentUser.MaxHealth;
        //healthText.text = $"{_currentUser.Health:F0}/{_currentUser.MaxHealth:F0}";

        //// Stamina
        //staminaSlider.value = _currentUser.Stamina / _currentUser.MaxStamina;
        //staminaText.text = $"{_currentUser.Stamina:F0}/{_currentUser.MaxStamina:F0}";
    }

    // Call this when a mission is completed
    public void ShowMissionComplete(float xpReward)
    {
        missionCompletePanel.SetActive(true);
        xpRewardText.text = $"+{xpReward:F0} XP";
        _currentUser.AddExperience(xpReward);
        UpdateUI();
    }

    // Button callback
    //public void CloseMissionCompletePanel()
    //{
    //    missionCompletePanel.SetActive(false);
    //}

    //// Example damage/heal methods
    //public void TakeDamage(float amount)
    //{
    //    _currentUser.Health -= amount;
    //    UpdateUI();
    //}

    //public void Heal(float amount)
    //{
    //    _currentUser.Health += amount;
    //    UpdateUI();
    //}
}