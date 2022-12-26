using System;
using System.Collections.Generic;

using RegionDefender.Core.Code.Enums;
using RegionDefender.Core.Code.Networking;

using LiteNetLib.Utils;

namespace RegionDefender.Core.Code.Registers;

public class PacketRegistry
{
	public void Register<T>(PacketType packetType) where T : GamePacket
	{
		if (packetType == PacketType.Unknown)
		{
			throw new Exception($"Invalid PacketRegistry.Register<{typeof(T).Namespace}.{typeof(T).Name}>(PacketType.Unknown)");
		}
		_entries.Add(packetType, (T)Activator.CreateInstance(typeof(T)));
	}

	public void TriggerHandler(PacketType packetType, NetDataReader reader, uint srcNetId)
	{
		GetPacketCached(packetType).TriggerHandler(reader, srcNetId);
	}
	public GamePacket GetPacketCached(PacketType packetType)
	{
		if (packetType == PacketType.Unknown)
			throw new Exception($"PacketType.Unknown is not allowed here.");

		GamePacket basePacket;
		if (!_entries.TryGetValue(packetType, out basePacket))
		{
			throw new Exception($"PacketType.{packetType} doesn't have a class registered to it!");
		}
		return basePacket;
	}

	public PacketType GetPacketType(GamePacket netPacket)
	{
		PacketType result = PacketType.Unknown;
		foreach (KeyValuePair<PacketType, GamePacket> pair in _entries)
		{
			if (pair.Value.GetType() == netPacket.GetType())
			{
				result = pair.Key;
				break;
			}
		}

		return result;
	}

	readonly private Dictionary<PacketType, GamePacket> _entries = new Dictionary<PacketType, GamePacket>();
}