using System;

using RegionDefender.Core.Code.Networking.Core;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Networking;

public partial class GamePacket
{
	public delegate void OnPacketEvent( object source, GamePacketEventArgs e );
	public virtual void TriggerHandler( NetDataReader reader, uint srcNetId )
	{
		Deserialize( reader );
		PacketEvent?.Invoke( this, new GamePacketEventArgs( this, srcNetId ) );
	}
	
	public event OnPacketEvent PacketEvent;

	public virtual void Serialize( NetDataWriter writer )
	{
		throw new NotImplementedException( );
	}
	public virtual void Deserialize( NetDataReader reader )
	{
		throw new NotImplementedException( );
	}
}