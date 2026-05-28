using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

public static class SpeechBubbleManager : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_bubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_tradeBubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_gameRequestBubbles;

	private static readonly System.IntPtr NativeFieldInfoPtr_speechBubbleParent;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentSpeechBubble;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentTradeBubble;

	private static readonly System.IntPtr NativeFieldInfoPtr_currentGameRequestBubble;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetSpeechBubbleParent_Public_Static_GameObject_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Populate_Private_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAvailableSpeechBubble_Public_Static_SpeechBubble_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CloseAllTradeBubbles_Internal_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAvailableTradeBubble_Public_Static_TradeBubble_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CloseAllMultiplayerMinigameBubbles_Internal_Static_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CloseMultiplayerMinigameBubbleByID_Internal_Static_Void_String_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAvailableMultiplayerMinigameBubble_Public_Static_MultiplayerMinigameBubble_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Clear_Public_Static_Void_0;

	public unsafe static Il2CppReferenceArray<SpeechBubble> bubbles
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_bubbles, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpeechBubble>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_bubbles, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<TradeBubble> tradeBubbles
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_tradeBubbles, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TradeBubble>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_tradeBubbles, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static Il2CppReferenceArray<MultiplayerMinigameBubble> gameRequestBubbles
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_gameRequestBubbles, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MultiplayerMinigameBubble>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_gameRequestBubbles, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static GameObject speechBubbleParent
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_speechBubbleParent, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_speechBubbleParent, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)gameObject));
		}
	}

	public unsafe static int currentSpeechBubble
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentSpeechBubble, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentSpeechBubble, (void*)(&num));
		}
	}

	public unsafe static int currentTradeBubble
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentTradeBubble, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentTradeBubble, (void*)(&num));
		}
	}

	public unsafe static int currentGameRequestBubble
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_currentGameRequestBubble, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_currentGameRequestBubble, (void*)(&num));
		}
	}

	static SpeechBubbleManager()
	{
		Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SpeechBubbleManager");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr);
		NativeFieldInfoPtr_bubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "bubbles");
		NativeFieldInfoPtr_tradeBubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "tradeBubbles");
		NativeFieldInfoPtr_gameRequestBubbles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "gameRequestBubbles");
		NativeFieldInfoPtr_speechBubbleParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "speechBubbleParent");
		NativeFieldInfoPtr_currentSpeechBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "currentSpeechBubble");
		NativeFieldInfoPtr_currentTradeBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "currentTradeBubble");
		NativeFieldInfoPtr_currentGameRequestBubble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, "currentGameRequestBubble");
		NativeMethodInfoPtr_GetSpeechBubbleParent_Public_Static_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681372);
		NativeMethodInfoPtr_Populate_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681373);
		NativeMethodInfoPtr_GetAvailableSpeechBubble_Public_Static_SpeechBubble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681374);
		NativeMethodInfoPtr_CloseAllTradeBubbles_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681375);
		NativeMethodInfoPtr_GetAvailableTradeBubble_Public_Static_TradeBubble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681376);
		NativeMethodInfoPtr_CloseAllMultiplayerMinigameBubbles_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681377);
		NativeMethodInfoPtr_CloseMultiplayerMinigameBubbleByID_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681378);
		NativeMethodInfoPtr_GetAvailableMultiplayerMinigameBubble_Public_Static_MultiplayerMinigameBubble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681379);
		NativeMethodInfoPtr_Clear_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpeechBubbleManager>.NativeClassPtr, 100681380);
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 326371, RefRangeEnd = 326378, XrefRangeStart = 326290, XrefRangeEnd = 326371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static GameObject GetSpeechBubbleParent()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetSpeechBubbleParent_Public_Static_GameObject_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<GameObject>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326475, RefRangeEnd = 326476, XrefRangeStart = 326378, XrefRangeEnd = 326475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Populate()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Populate_Private_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326499, RefRangeEnd = 326500, XrefRangeStart = 326476, XrefRangeEnd = 326499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static SpeechBubble GetAvailableSpeechBubble()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAvailableSpeechBubble_Public_Static_SpeechBubble_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<SpeechBubble>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 326525, RefRangeEnd = 326532, XrefRangeStart = 326500, XrefRangeEnd = 326525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CloseAllTradeBubbles()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CloseAllTradeBubbles_Internal_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326555, RefRangeEnd = 326556, XrefRangeStart = 326532, XrefRangeEnd = 326555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static TradeBubble GetAvailableTradeBubble()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAvailableTradeBubble_Public_Static_TradeBubble_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<TradeBubble>(intPtr) : null;
	}

	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 326581, RefRangeEnd = 326588, XrefRangeStart = 326556, XrefRangeEnd = 326581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CloseAllMultiplayerMinigameBubbles()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CloseAllMultiplayerMinigameBubbles_Internal_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326617, RefRangeEnd = 326618, XrefRangeStart = 326588, XrefRangeEnd = 326617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void CloseMultiplayerMinigameBubbleByID(string playerID)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerID);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CloseMultiplayerMinigameBubbleByID_Internal_Static_Void_String_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326641, RefRangeEnd = 326642, XrefRangeStart = 326618, XrefRangeEnd = 326641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static MultiplayerMinigameBubble GetAvailableMultiplayerMinigameBubble()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAvailableMultiplayerMinigameBubble_Public_Static_MultiplayerMinigameBubble_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<MultiplayerMinigameBubble>(intPtr) : null;
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 326660, RefRangeEnd = 326661, XrefRangeStart = 326642, XrefRangeEnd = 326660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Clear()
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Clear_Public_Static_Void_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public SpeechBubbleManager(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
