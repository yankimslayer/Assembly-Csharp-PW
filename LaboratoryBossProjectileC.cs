using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class LaboratoryBossProjectileC : AIBase
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_Boolean_BlockType_0;

	static LaboratoryBossProjectileC()
	{
		Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LaboratoryBossProjectileC");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr, 100664283);
		NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr, 100664284);
		NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_Boolean_BlockType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr, 100664285);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 8429, XrefRangeEnd = 8455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LaboratoryBossProjectileC()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LaboratoryBossProjectileC>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 8455, XrefRangeEnd = 8461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Init(AIBase parent = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 8461, XrefRangeEnd = 8465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override bool UnderstandsBlock(World.BlockType block)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = (nint)(&block);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_UnderstandsBlock_Public_Virtual_Boolean_BlockType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public LaboratoryBossProjectileC(IntPtr pointer)
		: base(pointer)
	{
	}
}
