using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class CreateNewPlayerEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

	static CreateNewPlayerEvent()
	{
		Il2CppClassPointerStore<CreateNewPlayerEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CreateNewPlayerEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreateNewPlayerEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateNewPlayerEvent>.NativeClassPtr, 100664858);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14778, RefRangeEnd = 14779, XrefRangeStart = 14754, XrefRangeEnd = 14778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CreateNewPlayerEvent(bool newUser)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreateNewPlayerEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&newUser);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public CreateNewPlayerEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
