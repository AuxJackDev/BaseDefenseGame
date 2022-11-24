using System;

using FirstContact.Core.Code.Networking.Core;

using LiteNetLib.Utils;

namespace FirstContact.Core.Code.Networking;

public abstract class GamePacket
{
	public abstract void TriggerHandler(NetDataReader reader, uint srcNetId);

	public delegate void OnPacketEvent( object source, GamePacketEventArgs e );
	public event OnPacketEvent Event;

	public abstract void Serialize( NetDataWriter writer );
	public abstract void Deserialize( NetDataReader reader );
}