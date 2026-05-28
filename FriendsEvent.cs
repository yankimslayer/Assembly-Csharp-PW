using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class FriendsEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static FriendsEvent()
	{
		Il2CppClassPointerStore<FriendsEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FriendsEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FriendsEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendsEvent>.NativeClassPtr, 100664874);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 15405, RefRangeEnd = 15407, XrefRangeStart = 15383, XrefRangeEnd = 15405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FriendsEvent(string actionType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FriendsEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public FriendsEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
