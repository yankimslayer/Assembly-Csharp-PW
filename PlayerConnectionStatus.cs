public enum PlayerConnectionStatus : byte
{
	NotConnected,
	ConnectionFailed,
	TcpConnectionOpened,
	CheckingGameVersion,
	Encryption,
	CheckingCsvVersions,
	Authentication,
	InMenus,
	JoiningRoom,
	InRoom,
	InLimbo
}
