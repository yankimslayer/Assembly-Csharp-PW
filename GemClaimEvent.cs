using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class GemClaimEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0;

	static GemClaimEvent()
	{
		Il2CppClassPointerStore<GemClaimEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GemClaimEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GemClaimEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GemClaimEvent>.NativeClassPtr, 100664920);
	}

	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 16899, RefRangeEnd = 16905, XrefRangeStart = 16871, XrefRangeEnd = 16899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe GemClaimEvent(string type, int gemsGained)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GemClaimEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(type);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gemsGained;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public GemClaimEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
