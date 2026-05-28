using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using TMPro;

[Serializable]
public class ServerMessages : Channel
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0;

	private static readonly IntPtr NativeMethodInfoPtr_FormatText_Public_Virtual_Final_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0;

	static ServerMessages()
	{
		Il2CppClassPointerStore<ServerMessages>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ServerMessages");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServerMessages>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerMessages>.NativeClassPtr, 100681180);
		NativeMethodInfoPtr_FormatText_Public_Virtual_Final_Void_byref_ChatMessage_byref_TextMeshProUGUI_byref_ChatLine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerMessages>.NativeClassPtr, 100681181);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322495, XrefRangeEnd = 322498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ServerMessages(ChannelFormatting formatting)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServerMessages>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)formatting);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322498, XrefRangeEnd = 322505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

	public ServerMessages(IntPtr pointer)
		: base(pointer)
	{
	}
}
