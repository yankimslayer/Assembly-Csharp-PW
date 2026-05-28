using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class RecyclerNPCEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_Int32_0;

	static RecyclerNPCEvent()
	{
		Il2CppClassPointerStore<RecyclerNPCEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RecyclerNPCEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecyclerNPCEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecyclerNPCEvent>.NativeClassPtr, 100664910);
	}

	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 16635, RefRangeEnd = 16639, XrefRangeStart = 16596, XrefRangeEnd = 16635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RecyclerNPCEvent(string type, int gemsGained, string blockType, int amount)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecyclerNPCEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		*(IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(blockType);
		*(int**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = &amount;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public RecyclerNPCEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
