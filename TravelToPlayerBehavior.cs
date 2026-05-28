using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

public class TravelToPlayerBehavior : AIBehavior
{
	private static readonly IntPtr NativeFieldInfoPtr_potentialMapPoints;

	private static readonly IntPtr NativeFieldInfoPtr_maxTravelDistance;

	private static readonly IntPtr NativeFieldInfoPtr_initialWaitTime;

	private static readonly IntPtr NativeFieldInfoPtr_velocity;

	private static readonly IntPtr NativeFieldInfoPtr_waitingToMove;

	private static readonly IntPtr NativeFieldInfoPtr_targetMapPointX;

	private static readonly IntPtr NativeFieldInfoPtr_targetMapPointY;

	private static readonly IntPtr NativeFieldInfoPtr_parentOffsetX;

	private static readonly IntPtr NativeFieldInfoPtr_parentOffsetY;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetWaitTimeLeftInSeconds_Public_Double_0;

	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0;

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

	public unsafe float maxTravelDistance
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxTravelDistance);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_maxTravelDistance)) = num;
		}
	}

	public unsafe float initialWaitTime
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTime);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_initialWaitTime)) = num;
		}
	}

	public unsafe float velocity
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_velocity)) = num;
		}
	}

	public unsafe bool waitingToMove
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingToMove);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_waitingToMove)) = flag;
		}
	}

	public unsafe float targetMapPointX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointX)) = num;
		}
	}

	public unsafe float targetMapPointY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetMapPointY)) = num;
		}
	}

	public unsafe float parentOffsetX
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentOffsetX);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentOffsetX)) = num;
		}
	}

	public unsafe float parentOffsetY
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentOffsetY);
			return *(float*)num;
		}
		set
		{
			*(float*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parentOffsetY)) = num;
		}
	}

	static TravelToPlayerBehavior()
	{
		Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TravelToPlayerBehavior");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr);
		NativeFieldInfoPtr_potentialMapPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "potentialMapPoints");
		NativeFieldInfoPtr_maxTravelDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "maxTravelDistance");
		NativeFieldInfoPtr_initialWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "initialWaitTime");
		NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "velocity");
		NativeFieldInfoPtr_waitingToMove = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "waitingToMove");
		NativeFieldInfoPtr_targetMapPointX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "targetMapPointX");
		NativeFieldInfoPtr_targetMapPointY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "targetMapPointY");
		NativeFieldInfoPtr_parentOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "parentOffsetX");
		NativeFieldInfoPtr_parentOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, "parentOffsetY");
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664768);
		NativeMethodInfoPtr_StartAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664769);
		NativeMethodInfoPtr_StopAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664770);
		NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664771);
		NativeMethodInfoPtr_GetWaitTimeLeftInSeconds_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664772);
		NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr, 100664773);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12927, XrefRangeEnd = 12930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TravelToPlayerBehavior(AIBase parent)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TravelToPlayerBehavior>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12930, XrefRangeEnd = 12932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12932, XrefRangeEnd = 12938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UpdateParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UpdateParameters_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12938, XrefRangeEnd = 12942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 12942, XrefRangeEnd = 12986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Update(World world, double deltaTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)world);
		*(double**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &deltaTime;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Update_Public_Virtual_Final_Void_World_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TravelToPlayerBehavior(IntPtr pointer)
		: base(pointer)
	{
	}
}
