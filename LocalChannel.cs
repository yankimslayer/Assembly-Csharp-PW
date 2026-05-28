using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

[Serializable]
public class LocalChannel : Channel
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0;

	private static readonly IntPtr NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_Final_Boolean_0;

	static LocalChannel()
	{
		Il2CppClassPointerStore<LocalChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LocalChannel");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalChannel>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalChannel>.NativeClassPtr, 100681178);
		NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_Final_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalChannel>.NativeClassPtr, 100681179);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322487, XrefRangeEnd = 322495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe LocalChannel(ChannelFormatting formatting)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalChannel>.NativeClassPtr))
	{
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)formatting);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_ChannelFormatting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe override bool UsesSpeechBubbles()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_UsesSpeechBubbles_Public_Virtual_Final_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public LocalChannel(IntPtr pointer)
		: base(pointer)
	{
	}
}
