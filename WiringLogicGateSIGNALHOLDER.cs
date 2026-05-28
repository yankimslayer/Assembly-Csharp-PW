using System;
using System.Runtime.CompilerServices;
using BasicTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Kernys.Bson;

public class WiringLogicGateSIGNALHOLDER : WiringLogicGate
{
	private static readonly IntPtr NativeFieldInfoPtr_lastKnownInput;

	private static readonly IntPtr NativeFieldInfoPtr_activationTimeStamp;

	private static readonly IntPtr NativeFieldInfoPtr_holdDurationInSeconds;

	private static readonly IntPtr NativeFieldInfoPtr_holdDurationInTicks;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BlockType_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetHoldDurationInSeconds_Public_Void_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Virtual_Final_New_Int32_0;

	private static readonly IntPtr NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_Final_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_Disconnect_Public_Virtual_Boolean_Vector2i_0;

	private static readonly IntPtr NativeMethodInfoPtr_EvaluateInput_Public_Virtual_Final_Boolean_Boolean_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0;

	public unsafe WiringConfigData.SignalState lastKnownInput
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastKnownInput);
			return *(WiringConfigData.SignalState*)num;
		}
		set
		{
			*(WiringConfigData.SignalState*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_lastKnownInput)) = signalState;
		}
	}

	public unsafe long activationTimeStamp
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activationTimeStamp);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_activationTimeStamp)) = num;
		}
	}

	public unsafe int holdDurationInSeconds
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdDurationInSeconds);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdDurationInSeconds)) = num;
		}
	}

	public unsafe long holdDurationInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdDurationInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_holdDurationInTicks)) = num;
		}
	}

	static WiringLogicGateSIGNALHOLDER()
	{
		Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WiringLogicGateSIGNALHOLDER");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr);
		NativeFieldInfoPtr_lastKnownInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, "lastKnownInput");
		NativeFieldInfoPtr_activationTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, "activationTimeStamp");
		NativeFieldInfoPtr_holdDurationInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, "holdDurationInSeconds");
		NativeFieldInfoPtr_holdDurationInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, "holdDurationInTicks");
		NativeMethodInfoPtr__ctor_Public_Void_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674685);
		NativeMethodInfoPtr_SetHoldDurationInSeconds_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674686);
		NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674687);
		NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674688);
		NativeMethodInfoPtr_Disconnect_Public_Virtual_Boolean_Vector2i_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674689);
		NativeMethodInfoPtr_EvaluateInput_Public_Virtual_Final_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674690);
		NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674691);
		NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr, 100674692);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156649, XrefRangeEnd = 156650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WiringLogicGateSIGNALHOLDER(World.BlockType blockType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WiringLogicGateSIGNALHOLDER>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&blockType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_BlockType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe void SetHoldDurationInSeconds(int seconds)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&seconds);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetHoldDurationInSeconds_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe virtual int GetDefaultDurationInSeconds()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetDefaultDurationInSeconds_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe override bool CanExistWithoutConnections()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CanExistWithoutConnections_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156650, XrefRangeEnd = 156651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool Disconnect(Vector2i other)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&other);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_Disconnect_Public_Virtual_Boolean_Vector2i_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156651, XrefRangeEnd = 156664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool EvaluateInput(bool input)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&input);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_EvaluateInput_Public_Virtual_Final_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156664, XrefRangeEnd = 156680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override BSONObject GetAsBSON()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_GetAsBSON_Public_Virtual_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<BSONObject>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 156680, XrefRangeEnd = 156693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetViaBSON(BSONObject bson)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)bson);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_SetViaBSON_Public_Virtual_Void_BSONObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WiringLogicGateSIGNALHOLDER(IntPtr pointer)
		: base(pointer)
	{
	}
}
