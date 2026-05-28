using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class AIEnemies : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_hitAIEnemyByButtonAIMonoBehaviour;

	private static readonly System.IntPtr NativeFieldInfoPtr_hitAIEnemyByButtonAIEnemyPositionX;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempHitAIEnemyByButtonAIEnemyPositionX;

	private static readonly System.IntPtr NativeFieldInfoPtr_nearEnoughAIEnemyMonoBehaviour;

	private static readonly System.IntPtr NativeFieldInfoPtr_nearEnoughAIEnemyDistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempNearEnoughAIEnemyDistance;

	private static readonly System.IntPtr NativeFieldInfoPtr_tempNearEnoughAIEnemyCenterPoint;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayerDyingExplosion_Public_Static_Void_Vector3_Vector2i_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CanPlayerHitAIEnemy_Private_Static_Boolean_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitAIEnemy_Public_Static_Boolean_Single_Vector3_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_HitAIEnemyByButton_Public_Static_Boolean_Single_Direction_Vector3_Vector3_Vector2i_Vector2i_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DoGotHitFromPlayer_Public_Static_Void_Int32_BlockType_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetAIEnemyHealth_Public_Static_Void_Int32_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNearEnoughAIEnemyFromTouchPosition_Private_Static_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetNearEnoughAIEnemiesFromPosition_Private_Static_List_1_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Single_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyWorldPosition_Public_Static_Vector3_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAIEnemyWorldCenterPointPosition_Public_Static_Vector3_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_PlayAnimation_Public_Static_Void_Int32_AIEnemyAnimationAnimationNames_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetCurrentAnimation_Public_Static_AIEnemyAnimationAnimationNames_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ShouldDestroyWithoutDyingAnimation_Private_Static_Boolean_AIBase_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FlipAIEnemyRight_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_FlipAIEnemyLeft_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SetLastShootTimeForShotGunPatrol_Public_Static_Void_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetLastShootTimeForShotGunPatrol_Public_Static_Single_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ResetDoTouchDamageByTimers_Public_Static_Void_0;

	public unsafe static AIEnemyMonoBehaviourBase hitAIEnemyByButtonAIMonoBehaviour
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hitAIEnemyByButtonAIMonoBehaviour, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIEnemyMonoBehaviourBase>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hitAIEnemyByButtonAIMonoBehaviour, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIEnemyMonoBehaviourBase));
		}
	}

	public unsafe static float hitAIEnemyByButtonAIEnemyPositionX
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_hitAIEnemyByButtonAIEnemyPositionX, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_hitAIEnemyByButtonAIEnemyPositionX, (void*)(&num));
		}
	}

	public unsafe static float tempHitAIEnemyByButtonAIEnemyPositionX
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempHitAIEnemyByButtonAIEnemyPositionX, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempHitAIEnemyByButtonAIEnemyPositionX, (void*)(&num));
		}
	}

	public unsafe static AIEnemyMonoBehaviourBase nearEnoughAIEnemyMonoBehaviour
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nearEnoughAIEnemyMonoBehaviour, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIEnemyMonoBehaviourBase>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nearEnoughAIEnemyMonoBehaviour, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aIEnemyMonoBehaviourBase));
		}
	}

	public unsafe static float nearEnoughAIEnemyDistance
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_nearEnoughAIEnemyDistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_nearEnoughAIEnemyDistance, (void*)(&num));
		}
	}

	public unsafe static float tempNearEnoughAIEnemyDistance
	{
		get
		{
			Unsafe.SkipInit(out float result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempNearEnoughAIEnemyDistance, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempNearEnoughAIEnemyDistance, (void*)(&num));
		}
	}

	public unsafe static Vector3 tempNearEnoughAIEnemyCenterPoint
	{
		get
		{
			Unsafe.SkipInit(out Vector3 result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tempNearEnoughAIEnemyCenterPoint, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tempNearEnoughAIEnemyCenterPoint, (void*)(&vector));
		}
	}

	static AIEnemies()
	{
		Il2CppClassPointerStore<AIEnemies>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIEnemies");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr);
		NativeFieldInfoPtr_hitAIEnemyByButtonAIMonoBehaviour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "hitAIEnemyByButtonAIMonoBehaviour");
		NativeFieldInfoPtr_hitAIEnemyByButtonAIEnemyPositionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "hitAIEnemyByButtonAIEnemyPositionX");
		NativeFieldInfoPtr_tempHitAIEnemyByButtonAIEnemyPositionX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "tempHitAIEnemyByButtonAIEnemyPositionX");
		NativeFieldInfoPtr_nearEnoughAIEnemyMonoBehaviour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "nearEnoughAIEnemyMonoBehaviour");
		NativeFieldInfoPtr_nearEnoughAIEnemyDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "nearEnoughAIEnemyDistance");
		NativeFieldInfoPtr_tempNearEnoughAIEnemyDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "tempNearEnoughAIEnemyDistance");
		NativeFieldInfoPtr_tempNearEnoughAIEnemyCenterPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, "tempNearEnoughAIEnemyCenterPoint");
		NativeMethodInfoPtr_PlayerDyingExplosion_Public_Static_Void_Vector3_Vector2i_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663379);
		NativeMethodInfoPtr_CanPlayerHitAIEnemy_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663380);
		NativeMethodInfoPtr_HitAIEnemy_Public_Static_Boolean_Single_Vector3_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663381);
		NativeMethodInfoPtr_HitAIEnemyByButton_Public_Static_Boolean_Single_Direction_Vector3_Vector3_Vector2i_Vector2i_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663382);
		NativeMethodInfoPtr_DoGotHitFromPlayer_Public_Static_Void_Int32_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663383);
		NativeMethodInfoPtr_SetAIEnemyHealth_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663384);
		NativeMethodInfoPtr_GetNearEnoughAIEnemyFromTouchPosition_Private_Static_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663385);
		NativeMethodInfoPtr_GetNearEnoughAIEnemiesFromPosition_Private_Static_List_1_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663386);
		NativeMethodInfoPtr_GetAIEnemyWorldPosition_Public_Static_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663387);
		NativeMethodInfoPtr_GetAIEnemyWorldCenterPointPosition_Public_Static_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663388);
		NativeMethodInfoPtr_PlayAnimation_Public_Static_Void_Int32_AIEnemyAnimationAnimationNames_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663389);
		NativeMethodInfoPtr_GetCurrentAnimation_Public_Static_AIEnemyAnimationAnimationNames_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663390);
		NativeMethodInfoPtr_ShouldDestroyWithoutDyingAnimation_Private_Static_Boolean_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663391);
		NativeMethodInfoPtr_FlipAIEnemyRight_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663392);
		NativeMethodInfoPtr_FlipAIEnemyLeft_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663393);
		NativeMethodInfoPtr_SetLastShootTimeForShotGunPatrol_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663394);
		NativeMethodInfoPtr_GetLastShootTimeForShotGunPatrol_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663395);
		NativeMethodInfoPtr_ResetDoTouchDamageByTimers_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIEnemies>.NativeClassPtr, 100663396);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 902, RefRangeEnd = 903, XrefRangeStart = 870, XrefRangeEnd = 902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayerDyingExplosion(Vector3 point, Vector2i mapPoint, float distance)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&point);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayerDyingExplosion_Public_Static_Void_Vector3_Vector2i_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 918, RefRangeEnd = 924, XrefRangeStart = 903, XrefRangeEnd = 918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanPlayerHitAIEnemy(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanPlayerHitAIEnemy_Private_Static_Boolean_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924, XrefRangeEnd = 961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool HitAIEnemy(float timeToWait, Vector3 touchPoint, Vector2i mapPoint, World.BlockType topArmBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = (nint)(&timeToWait);
		*(Vector3**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &touchPoint;
		*(Vector2i**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(World.BlockType**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitAIEnemy_Public_Static_Boolean_Single_Vector3_Vector2i_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 961, XrefRangeEnd = 1114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool HitAIEnemyByButton(float timeToWait, Player.Direction direction, Vector3 hitterPoint, Vector3 touchPoint, Vector2i hitterMapPoint, Vector2i mapPoint, World.BlockType topArmBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[7];
		*ptr = (nint)(&timeToWait);
		*(Player.Direction**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &direction;
		*(Vector3**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &hitterPoint;
		*(Vector3**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = &touchPoint;
		*(Vector2i**)((byte*)ptr + checked((nuint)4u * unchecked((nuint)sizeof(System.IntPtr)))) = &hitterMapPoint;
		*(Vector2i**)((byte*)ptr + checked((nuint)5u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(World.BlockType**)((byte*)ptr + checked((nuint)6u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_HitAIEnemyByButton_Public_Static_Boolean_Single_Direction_Vector3_Vector3_Vector2i_Vector2i_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1130, RefRangeEnd = 1132, XrefRangeStart = 1114, XrefRangeEnd = 1130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DoGotHitFromPlayer(int aiEnemyID, World.BlockType topArmBlockType)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyID);
		*(World.BlockType**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &topArmBlockType;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DoGotHitFromPlayer_Public_Static_Void_Int32_BlockType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 1147, RefRangeEnd = 1150, XrefRangeStart = 1132, XrefRangeEnd = 1147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetAIEnemyHealth(int aiEnemyID, int newHealthValue)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyID);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &newHealthValue;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetAIEnemyHealth_Public_Static_Void_Int32_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1192, RefRangeEnd = 1193, XrefRangeStart = 1150, XrefRangeEnd = 1192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIEnemyMonoBehaviourBase GetNearEnoughAIEnemyFromTouchPosition(Vector3 touchPoint, Vector2i mapPoint, bool isHitting)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&touchPoint);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(bool**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &isHitting;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNearEnoughAIEnemyFromTouchPosition_Private_Static_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Boolean_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIEnemyMonoBehaviourBase>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1229, RefRangeEnd = 1230, XrefRangeStart = 1193, XrefRangeEnd = 1229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static List<AIEnemyMonoBehaviourBase> GetNearEnoughAIEnemiesFromPosition(Vector3 point, Vector2i mapPoint, float distance)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = (nint)(&point);
		*(Vector2i**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &mapPoint;
		*(float**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = &distance;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetNearEnoughAIEnemiesFromPosition_Private_Static_List_1_AIEnemyMonoBehaviourBase_Vector3_Vector2i_Single_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<AIEnemyMonoBehaviourBase>>(intPtr) : null;
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 1245, RefRangeEnd = 1248, XrefRangeStart = 1230, XrefRangeEnd = 1245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetAIEnemyWorldPosition(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyWorldPosition_Public_Static_Vector3_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1264, RefRangeEnd = 1265, XrefRangeStart = 1248, XrefRangeEnd = 1264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Vector3 GetAIEnemyWorldCenterPointPosition(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAIEnemyWorldCenterPointPosition_Public_Static_Vector3_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(Vector3*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(37)]
	[CachedScanResults(RefRangeStart = 1286, RefRangeEnd = 1323, XrefRangeStart = 1265, XrefRangeEnd = 1286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void PlayAnimation(int aiEnemyID, AIEnemyAnimationAnimationNames animation)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&aiEnemyID);
		*(AIEnemyAnimationAnimationNames**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &animation;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_PlayAnimation_Public_Static_Void_Int32_AIEnemyAnimationAnimationNames_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(22)]
	[CachedScanResults(RefRangeStart = 1333, RefRangeEnd = 1355, XrefRangeStart = 1323, XrefRangeEnd = 1333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIEnemyAnimationAnimationNames GetCurrentAnimation(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetCurrentAnimation_Public_Static_AIEnemyAnimationAnimationNames_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(AIEnemyAnimationAnimationNames*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe static bool ShouldDestroyWithoutDyingAnimation(AIBase aiBase)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)aiBase);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ShouldDestroyWithoutDyingAnimation_Private_Static_Boolean_AIBase_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1371, RefRangeEnd = 1378, XrefRangeStart = 1355, XrefRangeEnd = 1371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void FlipAIEnemyRight(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FlipAIEnemyRight_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1394, RefRangeEnd = 1401, XrefRangeStart = 1378, XrefRangeEnd = 1394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void FlipAIEnemyLeft(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FlipAIEnemyLeft_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1423, RefRangeEnd = 1424, XrefRangeStart = 1401, XrefRangeEnd = 1423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SetLastShootTimeForShotGunPatrol(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetLastShootTimeForShotGunPatrol_Public_Static_Void_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1445, RefRangeEnd = 1446, XrefRangeStart = 1424, XrefRangeEnd = 1445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float GetLastShootTimeForShotGunPatrol(int aiEnemyID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&aiEnemyID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetLastShootTimeForShotGunPatrol_Public_Static_Single_Int32_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(float*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1472, RefRangeEnd = 1473, XrefRangeStart = 1446, XrefRangeEnd = 1472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ResetDoTouchDamageByTimers()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ResetDoTouchDamageByTimers_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AIEnemies(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
