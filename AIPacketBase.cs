using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

public class AIPacketBase : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_serverTimeStamp;

	private static readonly System.IntPtr NativeFieldInfoPtr_enemyId;

	private static readonly System.IntPtr NativeFieldInfoPtr_command;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_AICommand_Int32_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetID_Public_Int32_0;

	public unsafe long serverTimeStamp
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_serverTimeStamp);
			return *(long*)num;
		}
		set
		{
			*(long*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_serverTimeStamp)) = num;
		}
	}

	public unsafe int enemyId
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemyId);
			return *(int*)num;
		}
		set
		{
			*(int*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_enemyId)) = num;
		}
	}

	public unsafe short command
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_command);
			return *(short*)num;
		}
		set
		{
			*(short*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_command)) = num;
		}
	}

	static AIPacketBase()
	{
		Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AIPacketBase");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr);
		NativeFieldInfoPtr_serverTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr, "serverTimeStamp");
		NativeFieldInfoPtr_enemyId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr, "enemyId");
		NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr, "command");
		NativeMethodInfoPtr__ctor_Public_Void_AICommand_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr, 100664545);
		NativeMethodInfoPtr_GetID_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr, 100664546);
	}

	[CallerCount(0)]
	public unsafe AIPacketBase(AICommand cmd, int id)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AIPacketBase>.NativeClassPtr))
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&cmd);
		*(int**)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = &id;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_AICommand_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	public unsafe int GetID()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetID_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(int*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	public AIPacketBase(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
