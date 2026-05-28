using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

public class ShotgunPatrolBullet : AIBase
{
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0;

	static ShotgunPatrolBullet()
	{
		Il2CppClassPointerStore<ShotgunPatrolBullet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ShotgunPatrolBullet");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShotgunPatrolBullet>.NativeClassPtr);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShotgunPatrolBullet>.NativeClassPtr, 100664466);
		NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShotgunPatrolBullet>.NativeClassPtr, 100664467);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 10610, XrefRangeEnd = 10636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ShotgunPatrolBullet()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShotgunPatrolBullet>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 10636, XrefRangeEnd = 10642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void Init(AIBase parent = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = stackalloc IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)parent);
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Init_Protected_Virtual_Final_Void_AIBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ShotgunPatrolBullet(IntPtr pointer)
		: base(pointer)
	{
	}
}
