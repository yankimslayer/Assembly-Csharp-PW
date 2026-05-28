using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

public static class WorldNameChecker : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_minWorldNameLength;

	private static readonly System.IntPtr NativeFieldInfoPtr_maxWorldNameLength;

	private static readonly System.IntPtr NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0;

	public unsafe static int minWorldNameLength
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_minWorldNameLength, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_minWorldNameLength, (void*)(&num));
		}
	}

	public unsafe static int maxWorldNameLength
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maxWorldNameLength, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maxWorldNameLength, (void*)(&num));
		}
	}

	static WorldNameChecker()
	{
		Il2CppClassPointerStore<WorldNameChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "WorldNameChecker");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldNameChecker>.NativeClassPtr);
		NativeFieldInfoPtr_minWorldNameLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldNameChecker>.NativeClassPtr, "minWorldNameLength");
		NativeFieldInfoPtr_maxWorldNameLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldNameChecker>.NativeClassPtr, "maxWorldNameLength");
		NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldNameChecker>.NativeClassPtr, 100678425);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 262145, RefRangeEnd = 262156, XrefRangeStart = 262038, XrefRangeEnd = 262145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NameValidity Validate(string worldName)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(worldName);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Validate_Public_Static_NameValidity_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(NameValidity*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public WorldNameChecker(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
