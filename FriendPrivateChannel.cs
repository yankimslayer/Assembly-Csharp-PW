using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using TMPro;

public class FriendPrivateChannel : Channel
{
	private static readonly IntPtr NativeFieldInfoPtr_storedPlayerNames;

	private static readonly IntPtr NativeFieldInfoPtr_storedPlayerWorlds;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0;

	private static readonly IntPtr NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_Final_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_Final_Void_ChatUI_0;

	private static readonly IntPtr NativeMethodInfoPtr_SendMessageViaPlayerList_Private_Void_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_StorePlayerNameFromID_Public_Static_Void_String_String_0;

	private static readonly IntPtr NativeMethodInfoPtr_FormatText_Public_Virtual_Final_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0;

	public unsafe static Dictionary<string, string> storedPlayerNames
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_storedPlayerNames, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_storedPlayerNames, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	public unsafe static Dictionary<string, string> storedPlayerWorlds
	{
		get
		{
			Unsafe.SkipInit(out IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_storedPlayerWorlds, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != (IntPtr)0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_storedPlayerWorlds, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)dictionary));
		}
	}

	static FriendPrivateChannel()
	{
		Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FriendPrivateChannel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr);
		NativeFieldInfoPtr_storedPlayerNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, "storedPlayerNames");
		NativeFieldInfoPtr_storedPlayerWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, "storedPlayerWorlds");
		NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681170);
		NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_Final_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681171);
		NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_Final_Void_ChatUI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681172);
		NativeMethodInfoPtr_SendMessageViaPlayerList_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681173);
		NativeMethodInfoPtr_StorePlayerNameFromID_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681174);
		NativeMethodInfoPtr_FormatText_Public_Virtual_Final_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr, 100681175);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322262, XrefRangeEnd = 322265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FriendPrivateChannel(ChannelFormatting formatting)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FriendPrivateChannel>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)formatting);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override void SetChannelVisibleName(string newName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(newName);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SetChannelVisibleName_Public_Virtual_Final_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322265, XrefRangeEnd = 322322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void ChannelButtonAction(ChatUI chatUI)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)chatUI);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ChannelButtonAction_Public_Virtual_Final_Void_ChatUI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322322, XrefRangeEnd = 322337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendMessageViaPlayerList(string playerName)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(playerName);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMessageViaPlayerList_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322337, XrefRangeEnd = 322355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StorePlayerNameFromID(string id, string name)
	{
		IntPtr* ptr = stackalloc IntPtr[2];
		*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
		*(IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)))) = IL2CPP.ManagedStringToIl2Cpp(name);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StorePlayerNameFromID_Public_Static_Void_String_String_0, (IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322355, XrefRangeEnd = 322481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void FormatText(ref ChatMessage msg, ref TextMeshProUGUI txt, ref ChatLine line)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[3];
		IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)msg);
		*ptr = (nint)(&intPtr);
		byte* num = (byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(IntPtr)));
		IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)txt);
		*(IntPtr**)num = &intPtr2;
		byte* num2 = (byte*)ptr + checked((nuint)2u * unchecked((nuint)sizeof(IntPtr)));
		IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)line);
		*(IntPtr**)num2 = &intPtr3;
		Unsafe.SkipInit(out IntPtr intPtr5);
		IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_FormatText_Public_Virtual_Final_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr5);
		Il2CppException.RaiseExceptionIfNecessary(intPtr5);
		IntPtr intPtr6 = intPtr;
		msg = ((intPtr6 == (IntPtr)0) ? null : new ChatMessage(intPtr6));
		IntPtr intPtr7 = intPtr2;
		txt = ((intPtr7 == (IntPtr)0) ? null : new TextMeshProUGUI(intPtr7));
		IntPtr intPtr8 = intPtr3;
		line = ((intPtr8 == (IntPtr)0) ? null : new ChatLine(intPtr8));
	}

	public FriendPrivateChannel(IntPtr pointer)
		: base(pointer)
	{
	}
}
