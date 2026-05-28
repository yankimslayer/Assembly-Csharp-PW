using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

public class TouchKnockbackMediumDamageModel : AIDamageModel
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AIBase_0;

	private static readonly IntPtr NativeMethodInfoPtr_DamagePlayerBasedOnArmor_Public_Virtual_Int32_Il2CppStructArray_1_BlockType_Int32_Int32_byref_Boolean_0;

	static TouchKnockbackMediumDamageModel()
	{
		Il2CppClassPointerStore<TouchKnockbackMediumDamageModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TouchKnockbackMediumDamageModel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TouchKnockbackMediumDamageModel>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchKnockbackMediumDamageModel>.NativeClassPtr, 100664784);
		NativeMethodInfoPtr_DamagePlayerBasedOnArmor_Public_Virtual_Int32_Il2CppStructArray_1_BlockType_Int32_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TouchKnockbackMediumDamageModel>.NativeClassPtr, 100664785);
	}

	[CallerCount(0)]
	public unsafe TouchKnockbackMediumDamageModel(AIBase parentObject)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TouchKnockbackMediumDamageModel>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parentObject);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 13049, XrefRangeEnd = 13050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override int DamagePlayerBasedOnArmor(Il2CppStructArray<World.BlockType> targetPlayerHotSpots, int additionalArmor, int additionalElementalArmor, out bool wasCritical)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[4];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)targetPlayerHotSpots);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = &additionalArmor;
		*(int**)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)))) = &additionalElementalArmor;
		*(void**)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(IntPtr)))) = Unsafe.AsPointer(ref wasCritical);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)this), NativeMethodInfoPtr_DamagePlayerBasedOnArmor_Public_Virtual_Int32_Il2CppStructArray_1_BlockType_Int32_Int32_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public TouchKnockbackMediumDamageModel(IntPtr pointer)
		: base(pointer)
	{
	}
}
