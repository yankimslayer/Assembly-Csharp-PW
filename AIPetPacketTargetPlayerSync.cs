using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class AIPetPacketTargetPlayerSync : AIPetPacketBase
{
	private static readonly IntPtr NativeFieldInfoPtr_targetID;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0;

	public unsafe string targetID
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetID);
			return IL2CPP.Il2CppStringToManaged(*(IntPtr*)num);
		}
		set
		{
			IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_targetID)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static AIPetPacketTargetPlayerSync()
	{
		Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPetPacketTargetPlayerSync");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr);
		NativeFieldInfoPtr_targetID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr, "targetID");
		NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr, 100677661);
		NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr, 100677662);
	}

	[CallerCount(0)]
	public unsafe AIPetPacketTargetPlayerSync(int id, string target)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPetPacketTargetPlayerSync>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = (nint)(&id);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(target);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(732)]
	[CachedScanResults(RefRangeStart = 6355, RefRangeEnd = 7087, XrefRangeStart = 6355, XrefRangeEnd = 7087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetTargetPlayerID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetTargetPlayerID_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public AIPetPacketTargetPlayerSync(IntPtr pointer)
		: base(pointer)
	{
	}
}
