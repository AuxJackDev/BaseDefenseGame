namespace RegionDefender.Core.Code.Enums;

public enum PacketType : byte
{
	Unknown,

	// Generic
	Handshake,
	Hello,
	AuthMe,
	Heartbeat,
	SetupClient,
	Disconnect,

	// Entity Management
	SpawnEntity,
	DestroyEntity,

	// Entity Updates
	EntityMoveDirection,
	EntityState,
	EntityRotate,
	EntityTeleport,

	// Structures

	// Mapping
	BorderStatus,
	
	// UI
	Notification,
}