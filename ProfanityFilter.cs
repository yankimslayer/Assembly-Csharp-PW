using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

public static class ProfanityFilter : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_defaultReplacement;

	private static readonly System.IntPtr NativeFieldInfoPtr_partialWordsList;

	private static readonly System.IntPtr NativeFieldInfoPtr_fullWordsList;

	private static readonly System.IntPtr NativeFieldInfoPtr_replacementWords;

	private static readonly System.IntPtr NativeMethodInfoPtr_LoadWordLists_Public_Static_Void_String_Dictionary_2_String_Int32_Dictionary_2_String_Int32_Il2CppStringArray_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Censor_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Validate_Public_Static_Boolean_String_0;

	public unsafe static string defaultReplacement
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_defaultReplacement, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_defaultReplacement, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static Dictionary<string, int> partialWordsList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_partialWordsList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_partialWordsList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, int> fullWordsList
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_fullWordsList, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_fullWordsList, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Il2CppStringArray replacementWords
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_replacementWords, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_replacementWords, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	static ProfanityFilter()
	{
		Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ProfanityFilter");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr);
		NativeFieldInfoPtr_defaultReplacement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, "defaultReplacement");
		NativeFieldInfoPtr_partialWordsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, "partialWordsList");
		NativeFieldInfoPtr_fullWordsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, "fullWordsList");
		NativeFieldInfoPtr_replacementWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, "replacementWords");
		NativeMethodInfoPtr_LoadWordLists_Public_Static_Void_String_Dictionary_2_String_Int32_Dictionary_2_String_Int32_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, 100678288);
		NativeMethodInfoPtr_Censor_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, 100678289);
		NativeMethodInfoPtr_Validate_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfanityFilter>.NativeClassPtr, 100678290);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 259428, XrefRangeEnd = 259439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void LoadWordLists(string defaultReplacement, Dictionary<string, int> partialWordsList = null, Dictionary<string, int> fullWordsList = null, Il2CppStringArray replacementWords = null)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[4];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(defaultReplacement);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)partialWordsList);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)fullWordsList);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)3u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)replacementWords);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_LoadWordLists_Public_Static_Void_String_Dictionary_2_String_Int32_Dictionary_2_String_Int32_Il2CppStringArray_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 259551, RefRangeEnd = 259562, XrefRangeStart = 259439, XrefRangeEnd = 259551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string Censor(this string str)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Censor_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 259603, RefRangeEnd = 259608, XrefRangeStart = 259562, XrefRangeEnd = 259603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Validate(this string input)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Validate_Public_Static_Boolean_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public ProfanityFilter(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
