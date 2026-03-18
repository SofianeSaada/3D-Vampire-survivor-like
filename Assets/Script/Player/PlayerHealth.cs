using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;
using KevinIglesias;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] HumanSoldierController _humanSoldierController;
    [Header("Cinemachine Camera")]
    [SerializeField] CinemachineCamera gameCamera;
    [SerializeField] CinemachineCamera deathCamera;
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        AudioManager.Instance.PlaySfX("damage");
        currentHealth -= damage;
        UpdateHealthUI();

        if (currentHealth == 0)
        {
            GameManager.Instance.TriggerGameOver();
            Player.Instance.GetComponent<PlayerInput>().DeactivateInput();
            StartCoroutine(Die());
        }

    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {

        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }

    private IEnumerator Die()
    {
        StartCameraTransition();
        _humanSoldierController.ChangeSoldierAction(SoldierAction.Death03);
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySfX("gameOver");
        yield return new WaitForSeconds(25);
        SceneManager.LoadScene("MainMenu");
        AudioManager.Instance.PlayMusic("MenuTheme");
    }

    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => maxHealth;


    private void StartCameraTransition()
    {
        if (deathCamera != null)
        {
            deathCamera.Priority = 15;
        }
    }

}