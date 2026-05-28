using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class WorldFavoriteEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	static WorldFavoriteEvent()
	{
		Il2CppClassPointerStore<WorldFavoriteEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldFavoriteEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldFavoriteEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldFavoriteEvent>.NativeClassPtr, 100664873);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 15361, XrefRangeEnd = 15383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe WorldFavoriteEvent(string actionType)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldFavoriteEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(actionType);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public WorldFavoriteEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
