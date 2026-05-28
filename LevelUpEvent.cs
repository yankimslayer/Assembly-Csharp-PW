using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class LevelUpEvent : BaseAnalyticsEvent
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

	static LevelUpEvent()
	{
		Il2CppClassPointerStore<LevelUpEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LevelUpEvent");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LevelUpEvent>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LevelUpEvent>.NativeClassPtr, 100664849);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 14540, RefRangeEnd = 14541, XrefRangeStart = 14503, XrefRangeEnd = 14540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LevelUpEvent(int level, int gemsBalance, int byteCoinBalance)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LevelUpEvent>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[3];
		*ptr = (nint)(&level);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &gemsBalance;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &byteCoinBalance;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public LevelUpEvent(IntPtr pointer)
		: base(pointer)
	{
	}
}
