using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

public class AimingMultiSpellCasterBehavior : AIBehavior
{
	private static readonly IntPtr NativeFieldInfoPtr_guardedMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_guardRange;

	private static readonly IntPtr NativeFieldInfoPtr_fireCooldownInSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_fireCooldownTimer;

	private static readonly IntPtr NativeFieldInfoPtr_projectileVelocity;

	private static readonly IntPtr NativeFieldInfoPtr_projectileLifetime;

	private static readonly IntPtr NativeFieldInfoPtr_projectileAngularOffset;

	private static readonly IntPtr NativeFieldInfoPtr_projectileXOffset;

	private static readonly IntPtr NativeFieldInfoPtr_projectileYOffset;

	private static readonly IntPtr NativeFieldInfoPtr_projectileAmount;

	private static readonly IntPtr NativeFieldInfoPtr_projectileCurve;

	private static readonly IntPtr NativeFieldInfoPtr_projectileRelativeAngle;

	private static readonly IntPtr NativeFieldInfoPtr_bulletType;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0;

	public unsafe List<Vector2i> guardedMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardedMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<List<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardedMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe int guardRange
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardRange);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_guardRange)) = num;
		}
	}

	public unsafe float fireCooldownInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireCooldownInSeconds);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireCooldownInSeconds)) = num;
		}
	}

	public unsafe float fireCooldownTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireCooldownTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_fireCooldownTimer)) = num;
		}
	}

	public unsafe float projectileVelocity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileVelocity);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileVelocity)) = num;
		}
	}

	public unsafe float projectileLifetime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileLifetime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileLifetime)) = num;
		}
	}

	public unsafe float projectileAngularOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngularOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAngularOffset)) = num;
		}
	}

	public unsafe float projectileXOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileXOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileXOffset)) = num;
		}
	}

	public unsafe float projectileYOffset
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileYOffset);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileYOffset)) = num;
		}
	}

	public unsafe int projectileAmount
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAmount);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileAmount)) = num;
		}
	}

	public unsafe float projectileCurve
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileCurve);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileCurve)) = num;
		}
	}

	public unsafe float projectileRelativeAngle
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileRelativeAngle);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_projectileRelativeAngle)) = num;
		}
	}

	public unsafe AIEnemyType bulletType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bulletType);
			return *(AIEnemyType*)num;
		}
		set
		{
			*(AIEnemyType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_bulletType)) = aIEnemyType;
		}
	}

	static AimingMultiSpellCasterBehavior()
	{
		Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AimingMultiSpellCasterBehavior");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr);
		NativeFieldInfoPtr_guardedMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "guardedMapPoints");
		NativeFieldInfoPtr_guardRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "guardRange");
		NativeFieldInfoPtr_fireCooldownInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "fireCooldownInSeconds");
		NativeFieldInfoPtr_fireCooldownTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "fireCooldownTimer");
		NativeFieldInfoPtr_projectileVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileVelocity");
		NativeFieldInfoPtr_projectileLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileLifetime");
		NativeFieldInfoPtr_projectileAngularOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileAngularOffset");
		NativeFieldInfoPtr_projectileXOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileXOffset");
		NativeFieldInfoPtr_projectileYOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileYOffset");
		NativeFieldInfoPtr_projectileAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileAmount");
		NativeFieldInfoPtr_projectileCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileCurve");
		NativeFieldInfoPtr_projectileRelativeAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "projectileRelativeAngle");
		NativeFieldInfoPtr_bulletType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, "bulletType");
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, 100664588);
		NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, 100664589);
		NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, 100664590);
		NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, 100664591);
		NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr, 100664592);
	}

	[CallerCount(0)]
	public unsafe AimingMultiSpellCasterBehavior(AIBase parent)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AimingMultiSpellCasterBehavior>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11619, XrefRangeEnd = 11625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void StartAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override void StopAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 11625, XrefRangeEnd = 11631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UpdateParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 2409, RefRangeEnd = 2413, XrefRangeStart = 2409, XrefRangeEnd = 2413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Update(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AimingMultiSpellCasterBehavior(IntPtr pointer)
		: base(pointer)
	{
	}
}
