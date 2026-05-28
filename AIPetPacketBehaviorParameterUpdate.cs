using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

public class AIPetPacketBehaviorParameterUpdate : AIPetPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_behaviorIndex;

	private static readonly IntPtr NativeFieldInfoPtr_parameters;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Il2CppStructArray_1_Single_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorIndex_Public_Int16_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetParameters_Public_Il2CppStructArray_1_Single_0;

	public unsafe short behaviorIndex
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorIndex);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_behaviorIndex)) = num;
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

	static AIPetPacketBehaviorParameterUpdate()
	{
		Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetPacketBehaviorParameterUpdate");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr);
		NativeFieldInfoPtr_behaviorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr, "behaviorIndex");
		NativeFieldInfoPtr_parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr, "parameters");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr, 100677652);
		NativeMethodInfoPtr_GetBehaviorIndex_Public_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr, 100677653);
		NativeMethodInfoPtr_GetParameters_Public_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr, 100677654);
	}

	[CallerCount(0)]
	public unsafe AIPetPacketBehaviorParameterUpdate(int id, short behaviorIndex, Il2CppStructArray<float> newParams)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetPacketBehaviorParameterUpdate>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&id);
		*(short**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &behaviorIndex;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)newParams);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int16_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe short GetBehaviorIndex()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetBehaviorIndex_Public_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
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

	public AIPetPacketBehaviorParameterUpdate(IntPtr pointer)
		: base(pointer)
	{
	}
}
