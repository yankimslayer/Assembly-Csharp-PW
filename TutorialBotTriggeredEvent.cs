using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public sealed class TutorialBotTriggeredEvent : Il2CppSystem.MulticastDelegate
{
	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TutorialBotData_0;

	static TutorialBotTriggeredEvent()
	{
		Il2CppClassPointerStore<TutorialBotTriggeredEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "TutorialBotTriggeredEvent");
		NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotTriggeredEvent>.NativeClassPtr, 100674532);
		NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TutorialBotData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TutorialBotTriggeredEvent>.NativeClassPtr, 100674533);
	}

	[CallerCount(833)]
	[CachedScanResults(RefRangeStart = 154221, RefRangeEnd = 155054, XrefRangeStart = 154217, XrefRangeEnd = 154221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe TutorialBotTriggeredEvent(Il2CppSystem.Object @object, System.IntPtr method)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TutorialBotTriggeredEvent>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)@object);
		*(System.IntPtr**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &method;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Invoke(TutorialBotData data)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)data);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TutorialBotData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public TutorialBotTriggeredEvent(System.IntPtr pointer)
		: base(pointer)
	{
	}

	public static implicit operator TutorialBotTriggeredEvent(System.Action<TutorialBotData> P_0)
	{
		return DelegateSupport.ConvertDelegate<TutorialBotTriggeredEvent>((System.Delegate)P_0);
	}

	public static TutorialBotTriggeredEvent operator +(TutorialBotTriggeredEvent P_0, TutorialBotTriggeredEvent P_1)
	{
		return ((Il2CppObjectBase)Il2CppSystem.Delegate.Combine(P_0, P_1)).Cast<TutorialBotTriggeredEvent>();
	}

	public static TutorialBotTriggeredEvent operator -(TutorialBotTriggeredEvent P_0, TutorialBotTriggeredEvent P_1)
	{
		object obj = Il2CppSystem.Delegate.Remove(P_0, P_1);
		if (obj != null)
		{
			obj = ((Il2CppObjectBase)obj).Cast<TutorialBotTriggeredEvent>();
		}
		return (TutorialBotTriggeredEvent)obj;
	}
}
