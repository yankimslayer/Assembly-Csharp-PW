using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class AIPetDataFactory : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnAIPetBase_Public_Static_AIPetBase_AIPetType_0;

	static AIPetDataFactory()
	{
		Il2CppClassPointerStore<AIPetDataFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetDataFactory");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetDataFactory>.NativeClassPtr);
		NativeMethodInfoPtr_SpawnAIPetBase_Public_Static_AIPetBase_AIPetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetDataFactory>.NativeClassPtr, 100677614);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 250639, XrefRangeEnd = 250642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIPetBase SpawnAIPetBase(AIPetType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnAIPetBase_Public_Static_AIPetBase_AIPetType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIPetBase>(intPtr) : null;
	}

	public AIPetDataFactory(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
