using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public static class PlayerAuthorityLevelHelper : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_Boolean_ClanMemberRank_ILockWorld_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_ILockSmall_0;

	static PlayerAuthorityLevelHelper()
	{
		Il2CppClassPointerStore<PlayerAuthorityLevelHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerAuthorityLevelHelper");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerAuthorityLevelHelper>.NativeClassPtr);
		NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_Boolean_ClanMemberRank_ILockWorld_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerAuthorityLevelHelper>.NativeClassPtr, 100678242);
		NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_ILockSmall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerAuthorityLevelHelper>.NativeClassPtr, 100678243);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 258772, RefRangeEnd = 258783, XrefRangeStart = 258761, XrefRangeEnd = 258772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerAuthorityLevel GetAuthorityLevelForNormalPlayer(string playerId, bool isPlayersClanWorld, ClanMemberRank clanMemberRank, ILockWorld lockWorld)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(bool**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &isPlayersClanWorld;
		*(ClanMemberRank**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &clanMemberRank;
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockWorld);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_Boolean_ClanMemberRank_ILockWorld_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerAuthorityLevel*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258783, XrefRangeEnd = 258791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static PlayerAuthorityLevel GetAuthorityLevelForNormalPlayer(string playerId, ILockSmall lockSmall)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerId);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)lockSmall);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAuthorityLevelForNormalPlayer_Public_Static_PlayerAuthorityLevel_String_ILockSmall_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerAuthorityLevel*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PlayerAuthorityLevelHelper(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
