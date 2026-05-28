using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using TMPro;

public static class SymbolConverter : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_asset;

	private static readonly System.IntPtr NativeFieldInfoPtr_flagAsset;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertSymbolsToSpriteTags_Public_Static_String_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConvertSpriteTagsToSymbols_Public_Static_String_String_0;

	public unsafe static TMP_SpriteAsset asset
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_asset, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_asset, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tMP_SpriteAsset));
		}
	}

	public unsafe static TMP_SpriteAsset flagAsset
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_flagAsset, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_flagAsset, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)tMP_SpriteAsset));
		}
	}

	static SymbolConverter()
	{
		Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SymbolConverter");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr);
		NativeFieldInfoPtr_asset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr, "asset");
		NativeFieldInfoPtr_flagAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr, "flagAsset");
		NativeMethodInfoPtr_ConvertSymbolsToSpriteTags_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr, 100676090);
		NativeMethodInfoPtr_ConvertSpriteTagsToSymbols_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolConverter>.NativeClassPtr, 100676091);
	}

	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 194629, RefRangeEnd = 194640, XrefRangeStart = 194527, XrefRangeEnd = 194629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ConvertSymbolsToSpriteTags(this string sourceString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertSymbolsToSpriteTags_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 194711, RefRangeEnd = 194719, XrefRangeStart = 194640, XrefRangeEnd = 194711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ConvertSpriteTagsToSymbols(this string sourceString)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceString);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConvertSpriteTagsToSymbols_Public_Static_String_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	public SymbolConverter(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
