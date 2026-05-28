using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

public static class AIDataFactory : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeMethodInfoPtr_SpawnAIBase_Public_Static_AIBase_AIEnemyType_0;

	static AIDataFactory()
	{
		Il2CppClassPointerStore<AIDataFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIDataFactory");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIDataFactory>.NativeClassPtr);
		NativeMethodInfoPtr_SpawnAIBase_Public_Static_AIBase_AIEnemyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIDataFactory>.NativeClassPtr, 100664149);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 7268, RefRangeEnd = 7269, XrefRangeStart = 7184, XrefRangeEnd = 7268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AIBase SpawnAIBase(AIEnemyType type)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = (nint)(&type);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SpawnAIBase_Public_Static_AIBase_AIEnemyType_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<AIBase>(intPtr) : null;
	}

	public AIDataFactory(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
