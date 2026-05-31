using Mirror;
using UnityEngine;

// Сообщение для старта игры
public struct GameStartMessage : NetworkMessage { }

public class MyNetworkManager : NetworkManager
{
    [SerializeField] private GameObject lobbyUI;
    [SerializeField] private GameObject gameUI;
    public static bool GameStarted = false;

    public override void OnStartServer()
    {
        base.OnStartServer();
        GameStarted = false;
        maxConnections = 2;
        // Регистрируем обработчик на сервере (если нужно)
        NetworkServer.RegisterHandler<GameStartMessage>(OnGameStartMessageReceivedOnServer);
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        base.OnServerAddPlayer(conn);
        if (numPlayers == 2 && !GameStarted)
        {
            GameStarted = true;
            // Отправляем сообщение всем клиентам
            NetworkServer.SendToAll(new GameStartMessage());
        }
    }

    private void OnGameStartMessageReceivedOnServer(NetworkConnectionToClient conn, GameStartMessage msg)
    {
        // Сервер ничего не делает с этим сообщением
    }

    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();
        if (lobbyUI != null) lobbyUI.SetActive(true);
        if (gameUI != null) gameUI.SetActive(false);
        GameStarted = false;
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        base.OnServerDisconnect(conn);
        if (numPlayers < 2) GameStarted = false;
    }
}