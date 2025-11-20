using System;
using System.Net;
using LiteNetLib;
using LiteNetLib.Utils;

public class GameServer : INetEventListener
{
    private NetManager server;
    public static void Main()
    {
        new GameServer().Run();
    }

    public void Run()
    {
        server = new NetManager(this);
        server.Start(9050);
        Console.WriteLine("Servidor UDP corriendo en puerto 9050");

        while (true)
        {
            server.PollEvents();
            System.Threading.Thread.Sleep(15);
        }
    }

    public void OnConnectionRequest(ConnectionRequest request)
    {
        request.Accept();
    }

    public void OnPeerConnected(NetPeer peer)
    {
    Console.WriteLine($"Cliente conectado: {peer.Address}");

    // Si hay 2 o más clientes conectados, enviar broadcast solo una vez
    if (server.ConnectedPeerList.Count == 2)  
    {  
        var writer = new NetDataWriter();  
        string mensaje = "{\"jugador\":0,\"pos_x\":0.0,\"pos_y\":0.0,\"pos_z\":0.0,\"obstaculo\":1}";  
        writer.Put(mensaje);  

        // Enviar a todos los clientes conectados
        foreach (var p in server.ConnectedPeerList)  
        {  
            p.Send(writer, DeliveryMethod.ReliableOrdered);  
        }  
        Console.WriteLine("Broadcast inicial enviado a los 2 clientes.");  
    }  }

    public void OnPeerDisconnected(NetPeer peer, DisconnectInfo info)
    {
        Console.WriteLine("Cliente desconectado");
    }

    public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
    {
        string text = reader.GetString();
        Console.WriteLine($" Recibido de {peer.Address}: {text}");
        var writer = new NetDataWriter();
        writer.Put(text); 
          foreach (var p in server.ConnectedPeerList)
        {
            if (p != peer) 
                p.Send(writer, DeliveryMethod.ReliableOrdered);
        }
        reader.Recycle();
    }
    
    public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType)
    {  
    }
    public void OnNetworkError(IPEndPoint endPoint, System.Net.Sockets.SocketError socketError)
    {
        Console.WriteLine($"Error de red: {socketError}");
    }

    public void OnNetworkLatencyUpdate(NetPeer peer, int latency)
    {
        
    }
}
