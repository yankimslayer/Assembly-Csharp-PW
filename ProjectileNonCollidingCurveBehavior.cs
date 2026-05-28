using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

public class ProjectileNonCollidingCurveBehavior : AIBehavior
{
	private static readonly IntPtr NativeFieldInfoPtr_potentialMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_initialWaitTimeInSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_initialWaitTimer;

	private static readonly IntPtr NativeFieldInfoPtr_lifetimeInSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_curveDirection;

	private static readonly IntPtr NativeFieldInfoPtr_waiting;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetWaitTimeLeftInSeconds_Public_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_IsWaiting_Public_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0;

	public unsafe Il2CppStructArray<Vector2i> potentialMapPoints
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialMapPoints);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2i>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_potentialMapPoints)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe float initialWaitTimeInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimeInSeconds);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimeInSeconds)) = num;
		}
	}

	public unsafe float initialWaitTimer
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimer);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTimer)) = num;
		}
	}

	public unsafe float lifetimeInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lifetimeInSeconds);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lifetimeInSeconds)) = num;
		}
	}

	public unsafe float curveDirection
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDirection);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_curveDirection)) = num;
		}
	}

	public unsafe bool waiting
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waiting);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waiting)) = flag;
		}
	}

	static ProjectileNonCollidingCurveBehavior()
	{
		Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ProjectileNonCollidingCurveBehavior");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr);
		NativeFieldInfoPtr_potentialMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "potentialMapPoints");
		NativeFieldInfoPtr_initialWaitTimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "initialWaitTimeInSeconds");
		NativeFieldInfoPtr_initialWaitTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "initialWaitTimer");
		NativeFieldInfoPtr_lifetimeInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "lifetimeInSeconds");
		NativeFieldInfoPtr_curveDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "curveDirection");
		NativeFieldInfoPtr_waiting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, "waiting");
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664739);
		NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664740);
		NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664741);
		NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664742);
		NativeMethodInfoPtr_GetWaitTimeLeftInSeconds_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664743);
		NativeMethodInfoPtr_IsWaiting_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664744);
		NativeMethodInfoPtr_Update_Public_Virtual_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr, 100664745);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 12689, RefRangeEnd = 12694, XrefRangeStart = 12686, XrefRangeEnd = 12689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ProjectileNonCollidingCurveBehavior(AIBase parent)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProjectileNonCollidingCurveBehavior>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12694, XrefRangeEnd = 12700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UpdateParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 12704, RefRangeEnd = 12709, XrefRangeStart = 12700, XrefRangeEnd = 12704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetWaitTimeLeftInSeconds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetWaitTimeLeftInSeconds_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(double*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe bool IsWaiting()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_IsWaiting_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12709, XrefRangeEnd = 12752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	public ProjectileNonCollidingCurveBehavior(IntPtr pointer)
		: base(pointer)
	{
	}
}
