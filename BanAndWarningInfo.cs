using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public sealed class BanAndWarningInfo : Il2CppSystem.ValueType
{
	private static readonly System.IntPtr NativeFieldInfoPtr_reason;

	private static readonly System.IntPtr NativeFieldInfoPtr_byWho;

	private static readonly System.IntPtr NativeFieldInfoPtr_howLongAgo;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0;

	public unsafe string reason
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reason);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_reason)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string byWho
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_byWho);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_byWho)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe string howLongAgo
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_howLongAgo);
			return IL2CPP.Il2CppStringToManaged(*(System.IntPtr*)num);
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_howLongAgo)), IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	static BanAndWarningInfo()
	{
		Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BanAndWarningInfo");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr);
		NativeFieldInfoPtr_reason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr, "reason");
		NativeFieldInfoPtr_byWho = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr, "byWho");
		NativeFieldInfoPtr_howLongAgo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr, "howLongAgo");
		NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr, 100667141);
	}

	[CallerCount(43)]
	[CachedScanResults(RefRangeStart = 67853, RefRangeEnd = 67896, XrefRangeStart = 67853, XrefRangeEnd = 67853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe BanAndWarningInfo(string _reason, string _byWho, string _howLongAgo)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[3];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(_reason);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_byWho);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(_howLongAgo);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_String_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this)), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public BanAndWarningInfo(System.IntPtr pointer)
		: base(pointer)
	{
	}

	public BanAndWarningInfo()
		: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BanAndWarningInfo>.NativeClassPtr))
	{
	}
}
