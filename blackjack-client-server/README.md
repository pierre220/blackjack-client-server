# Networked Blackjack (C#)

Class project: a Windows Forms Blackjack client and a multithreaded TCP server (.NET Framework 4.7.2).

- `Server/`: accepts up to five clients and relays messages between them
- `Client/`: Blackjack table and messaging
- `Packet/`: shared message classes

## Run
1. In Visual Studio, build `Server/Server.csproj` and `Client/Client.csproj`.
2. Start the server and click **Start Server**.
3. Start the client, enter `127.0.0.1` and click **Connect**.

The server listens on port 3005, on the same computer only.

## Limitations
- Double Down is not implemented, and Split only shows the hand total.
- Each client keeps its own deck.
- Uses `BinaryFormatter`, which is unsafe with untrusted data.
