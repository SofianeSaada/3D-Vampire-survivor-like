using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.Cinemachine;

public class MenuManager : MonoBehaviour
{
    [Header("Menu UI")]
    [SerializeField] GameObject menuPanel;

    [Header("Cinemachine Cameras")]
    [SerializeField] CinemachineCamera menuCamera;
    [SerializeField] CinemachineCamera transitionCamera;

    [Header("Timing Settings")]
    [SerializeField] float fadeOutDuration;
    [SerializeField] float cameraTransitionDuration;

    [Header("Scene")]
    [SerializeField] string gameSceneName = "GameScene";

    public void PlayGame()
    {
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySfX("startRound");
        StartCoroutine(PlayGameSequence());
    }

    private IEnumerator PlayGameSequence()
    {
        yield return StartCoroutine(FadeOutMenu());
        StartCameraTransition();
        yield return new WaitForSeconds(cameraTransitionDuration);

        SceneManager.LoadScene(gameSceneName);
        AudioManager.Instance.PlayMusic("Main_Theme");
    }

    private void StartCameraTransition()
    {
        if (transitionCamera != null)
        {
            transitionCamera.Priority = 15;
        }
    }

    private IEnumerator FadeOutMenu()
    {
        CanvasGroup canvasGroup = menuPanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = menuPanel.AddComponent<CanvasGroup>();
        }

        float elapsedTime = 0f;

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        menuPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}