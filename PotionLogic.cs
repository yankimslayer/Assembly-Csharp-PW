using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Kernys.Bson;

public class PotionLogic : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_CanUsePotion_Public_Static_Boolean_PotionData_byref_NotificationType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoPotionPreMessageAction_Public_Static_Void_PotionData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UsePotionOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_World_PotionData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetPotionEffectOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_PotionData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_UsePotion_Public_Static_Boolean_PlayerData_World_PotionData_BSONObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetPotionEffect_Public_Static_Boolean_PlayerData_PotionData_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBlockDamageMultiplierForBuffType_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetBattleDamageMultiplierForBuffType_Public_Static_Single_Int32_0;

	static PotionLogic()
	{
		Il2CppClassPointerStore<PotionLogic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PotionLogic");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr);
		NativeMethodInfoPtr_CanUsePotion_Public_Static_Boolean_PotionData_byref_NotificationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678280);
		NativeMethodInfoPtr_DoPotionPreMessageAction_Public_Static_Void_PotionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678281);
		NativeMethodInfoPtr_UsePotionOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_World_PotionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678282);
		NativeMethodInfoPtr_ResetPotionEffectOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_PotionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678283);
		NativeMethodInfoPtr_UsePotion_Public_Static_Boolean_PlayerData_World_PotionData_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678284);
		NativeMethodInfoPtr_ResetPotionEffect_Public_Static_Boolean_PlayerData_PotionData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678285);
		NativeMethodInfoPtr_GetBlockDamageMultiplierForBuffType_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678286);
		NativeMethodInfoPtr_GetBattleDamageMultiplierForBuffType_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PotionLogic>.NativeClassPtr, 100678287);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259348, XrefRangeEnd = 259383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanUsePotion(PotionDatas.PotionData potion, out NotificationController.NotificationType notificationType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		*(void**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = Unsafe.AsPointer(ref notificationType);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanUsePotion_Public_Static_Boolean_PotionData_byref_NotificationType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static void DoPotionPreMessageAction(PotionDatas.PotionData potion)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoPotionPreMessageAction_Public_Static_Void_PotionData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 259394, RefRangeEnd = 259395, XrefRangeStart = 259383, XrefRangeEnd = 259394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void UsePotionOnRemote(PlayerData playerData, NetworkPlayer player, World world, PotionDatas.PotionData potion)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UsePotionOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_World_PotionData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe static void ResetPotionEffectOnRemote(PlayerData playerData, NetworkPlayer player, PotionDatas.PotionData potion)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)player);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetPotionEffectOnRemote_Public_Static_Void_PlayerData_NetworkPlayer_PotionData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259395, XrefRangeEnd = 259412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool UsePotion(PlayerData playerData, World world, PotionDatas.PotionData potion, BSONObject returnMessage)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)returnMessage);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UsePotion_Public_Static_Boolean_PlayerData_World_PotionData_BSONObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259412, XrefRangeEnd = 259428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool ResetPotionEffect(PlayerData playerData, PotionDatas.PotionData potion)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)playerData);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)potion);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetPotionEffect_Public_Static_Boolean_PlayerData_PotionData_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetBlockDamageMultiplierForBuffType(int buff)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&buff);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBlockDamageMultiplierForBuffType_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static float GetBattleDamageMultiplierForBuffType(int buff)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&buff);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBattleDamageMultiplierForBuffType_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public PotionLogic(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
