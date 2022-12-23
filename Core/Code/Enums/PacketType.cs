namespace FirstContact.Core.Code.Enums;

public enum PacketType : byte
{
	Unknown,

	// Generic
	Handshake,
	Hello,
	AuthMe,
	Heartbeat,
	SetupClient,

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
}