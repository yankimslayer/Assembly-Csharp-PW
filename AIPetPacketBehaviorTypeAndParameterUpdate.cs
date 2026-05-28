using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

public class AIPetPacketBehaviorTypeAndParameterUpdate : AIPetPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_behaviorTimestampInTicks;

	private static readonly IntPtr NativeFieldInfoPtr_parameters;

	private static readonly IntPtr NativeFieldInfoPtr_newBehaviorTypeIndex;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Il2CppStructArray_1_Single_Int16_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParameters_Public_Il2CppStructArray_1_Single_0;

	public unsafe long behaviorTimestampInTicks
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorTimestampInTicks)) = num;
		}
	}

	public unsafe Il2CppStructArray<float> parameters
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parameters);
			IntPtr intPtr = *(IntPtr*)num;
			return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_parameters)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe short newBehaviorTypeIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBehaviorTypeIndex);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_newBehaviorTypeIndex)) = num;
		}
	}

	static AIPetPacketBehaviorTypeAndParameterUpdate()
	{
		Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetPacketBehaviorTypeAndParameterUpdate");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr);
		NativeFieldInfoPtr_behaviorTimestampInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, "behaviorTimestampInTicks");
		NativeFieldInfoPtr_parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, "parameters");
		NativeFieldInfoPtr_newBehaviorTypeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, "newBehaviorTypeIndex");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Il2CppStructArray_1_Single_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, 100677655);
		NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, 100677656);
		NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, 100677657);
		NativeMethodInfoPtr_GetParameters_Public_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr, 100677658);
	}

	[CallerCount(0)]
	public unsafe AIPetPacketBehaviorTypeAndParameterUpdate(int id, long timestamp, Il2CppStructArray<float> newParams, short newTypeIndex)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetPacketBehaviorTypeAndParameterUpdate>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = (nint)(&id);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &timestamp;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newParams);
		*(short**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &newTypeIndex;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_Il2CppStructArray_1_Single_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe long GetBehaviorStartTimestampInTicks()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(long*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	public unsafe short GetBehaviorTypeIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorTypeIndex_Public_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(short*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 3104, RefRangeEnd = 3109, XrefRangeStart = 3104, XrefRangeEnd = 3109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<float> GetParameters()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetParameters_Public_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr) : null;
	}

	public AIPetPacketBehaviorTypeAndParameterUpdate(IntPtr pointer)
		: base(pointer)
	{
	}
}
