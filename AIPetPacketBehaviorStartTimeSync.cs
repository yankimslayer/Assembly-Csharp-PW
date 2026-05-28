using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPetPacketBehaviorStartTimeSync : AIPetPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_behaviorTimestampInTicks;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0;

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

	static AIPetPacketBehaviorStartTimeSync()
	{
		Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetPacketBehaviorStartTimeSync");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr);
		NativeFieldInfoPtr_behaviorTimestampInTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr, "behaviorTimestampInTicks");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr, 100677659);
		NativeMethodInfoPtr_GetBehaviorStartTimestampInTicks_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr, 100677660);
	}

	[CallerCount(0)]
	public unsafe AIPetPacketBehaviorStartTimeSync(int id, long behaviorStart)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetPacketBehaviorStartTimeSync>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&id);
		*(long**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &behaviorStart;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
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

	public AIPetPacketBehaviorStartTimeSync(IntPtr pointer)
		: base(pointer)
	{
	}
}
