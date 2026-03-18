using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShopInteractionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI interactionText;

    [Header("Input")]
    [SerializeField] private PlayerInput playerInput;

    private string shopSceneName = "ShopScene";

    private bool isInShopZone = false;
    private bool isShopOpen = false;

    private GameManager GMI;
    private Player PI;

    private void Start()
    {
        GMI = GameManager.Instance;
        PI = Player.Instance;

        HideInteractionText();

        if (playerInput != null)
        {
            playerInput.actions["Interact"].performed += OnInteractPressed;
        }
    }

    private void OnDestroy()
    {
        if (playerInput != null)
        {
            playerInput.actions["Interact"].performed -= OnInteractPressed;
        }
    }

    private void Update()
    {
        if (isShopOpen && playerInput != null && playerInput.actions["Cancel"].triggered)
        {
            CloseShop();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Player>(out _))
        {
            isInShopZone = true;
            string interactKey = playerInput.actions["interact"].GetBindingDisplayString();
            ShowInteractionText(interactKey + " to open the shop");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Player>(out _))
        {
            isInShopZone = false;
            HideInteractionText();
        }
    }

    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        if (!isInShopZone) return;

        if (!isShopOpen)
            OpenShop();
        else
            CloseShop();
    }

    private void OpenShop()
    {
        if (isShopOpen) return;

        GMI.PauseGame();
        isShopOpen = true;
        HideInteractionText();

        if (playerInput == null)
            CachePlayerInput();

        playerInput.SwitchCurrentActionMap("UI");
        SceneManager.LoadSceneAsync(shopSceneName, LoadSceneMode.Additive).completed += OnShopSceneLoaded;
    }

    private void OnShopSceneLoaded(AsyncOperation op)
    {
        isShopOpen = true;


        Scene shopScene = SceneManager.GetSceneByName(shopSceneName);

        GameObject firstSelectable = null;
        foreach (var root in shopScene.GetRootGameObjects())
        {
            firstSelectable = FindFirstSelectable(root);
            if (firstSelectable != null)
                break;
        }

        if (firstSelectable != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectable);
        }
    }

    private void CloseShop()
    {
        if (!isShopOpen) return;
        SceneManager.UnloadSceneAsync(shopSceneName).completed += OnShopSceneUnloaded;
    }

    private void OnShopSceneUnloaded(AsyncOperation op)
    {
        isShopOpen = false;
        GMI.PauseGame();

        if (playerInput == null)
            CachePlayerInput();

        playerInput.SwitchCurrentActionMap("Player");

        EventSystem.current.SetSelectedGameObject(null);

        if (isInShopZone)
        {
            string interactKey = playerInput.actions["interact"].GetBindingDisplayString();
            ShowInteractionText(interactKey + " to open the shop");
        }
    }

    private void CachePlayerInput()
    {
        if (PI != null)
            playerInput = PI.GetComponent<PlayerInput>();
        else
            Debug.LogWarning("Player instance or PlayerInput not found to cache.");
    }

    private GameObject FindFirstSelectable(GameObject root)
    {
        var selectables = root.GetComponentsInChildren<UnityEngine.UI.Selectable>(true);
        foreach (var selectable in selectables)
        {
            if (selectable.interactable && selectable.navigation.mode != UnityEngine.UI.Navigation.Mode.None)
            {
                return selectable.gameObject;
            }
        }
        return null;
    }

    private void ShowInteractionText(string message)
    {
        if (interactionText != null)
        {
            interactionText.gameObject.SetActive(true);
            interactionText.text = message;
        }
    }

    private void HideInteractionText()
    {
        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }
}
