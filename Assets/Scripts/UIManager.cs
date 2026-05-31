using Mirror;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public InputField ipInput;
    public TMP_Text statusText;
    public GameObject lobbyPanel;
    public GameObject gamePanel;

    private void Start()
    {
        // Регистрируем обработчик сообщения на клиенте
        NetworkClient.RegisterHandler<GameStartMessage>(OnGameStarted);
    }

    public void HostGame()
    {
        NetworkManager.singleton.StartHost();
        statusText.text = "Hosting...";
        lobbyPanel.SetActive(false);
    }

    public void JoinGame()
    {
        NetworkManager.singleton.networkAddress = ipInput.text;
        NetworkManager.singleton.StartClient();
        statusText.text = "Joining...";
        lobbyPanel.SetActive(false);
    }

    private void OnGameStarted(GameStartMessage msg)
    {
        MyNetworkManager.GameStarted = true;
        lobbyPanel.SetActive(false);
        gamePanel.SetActive(true);

        // Активируем управление для локального игрока
        var players = Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        foreach (var player in players)
        {
            if (player.isLocalPlayer)
                player.canControl = true;
        }
    }

    void Update()
    {
        // Можно оставить как резервное отображение, но основное теперь в OnGameStarted
        if (NetworkServer.active && NetworkClient.isConnected && MyNetworkManager.GameStarted)
        {
            lobbyPanel.SetActive(false);
            gamePanel.SetActive(true);
        }
    }
}