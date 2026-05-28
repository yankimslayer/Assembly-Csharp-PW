public enum NameValidity : byte
{
	Ok,
	IsNull,
	TooShort,
	TooLong,
	ContainsIllegalChars,
	Banned,
	NotValid,
	ReservedName,
	MaxChangeReached
}
