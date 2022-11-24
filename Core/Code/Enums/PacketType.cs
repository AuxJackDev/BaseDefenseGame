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
	KickPlayer,
	Notification,

	// Entity Management
	SpawnEntity,
	DestroyEntity,

	// Entity Updates
	EntityMoveState,
	EntityRotate,
	EntityTeleport,
	EntityInteraction,
	EntitySetStat,

	// Structures

	// Mapping
}