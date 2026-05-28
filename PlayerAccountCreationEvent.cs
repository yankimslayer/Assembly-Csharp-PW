using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class PlayerAccountCreationEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static PlayerAccountCreationEvent()
	{
		Il2CppClassPointerStore<PlayerAccountCreationEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlayerAccountCreationEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerAccountCreationEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerAccountCreationEvent>.NativeClassPtr, 100664896);
	}

	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 16151, RefRangeEnd = 16154, XrefRangeStart = 16129, XrefRangeEnd = 16151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PlayerAccountCreationEvent(string actionType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerAccountCreationEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public PlayerAccountCreationEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
