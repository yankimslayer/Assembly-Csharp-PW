using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class RobeCasterSpell01 : AIBase
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0;

	static RobeCasterSpell01()
	{
		Il2CppClassPointerStore<RobeCasterSpell01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "RobeCasterSpell01");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RobeCasterSpell01>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RobeCasterSpell01>.NativeClassPtr, 100664433);
		NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RobeCasterSpell01>.NativeClassPtr, 100664434);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 10170, XrefRangeEnd = 10196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe RobeCasterSpell01()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RobeCasterSpell01>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 10196, XrefRangeEnd = 10202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Init(AIBase parent = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public RobeCasterSpell01(IntPtr pointer)
		: base(pointer)
	{
	}
}
