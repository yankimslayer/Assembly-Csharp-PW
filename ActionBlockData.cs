using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

public class ActionBlockData : MonoBehaviour
{
	private static readonly IntPtr NativeFieldInfoPtr_blockType;

	private static readonly IntPtr NativeFieldInfoPtr_tool;

	private static readonly IntPtr NativeFieldInfoPtr_inventoryItemType;

	private static readonly IntPtr NativeMethodInfoPtr_GetAsInventoryKey_Public_InventoryKey_0;

	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe World.BlockType blockType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType);
			return *(World.BlockType*)num;
		}
		set
		{
			*(World.BlockType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_blockType)) = blockType;
		}
	}

	public unsafe WorldController.SelectedTool tool
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tool);
			return *(WorldController.SelectedTool*)num;
		}
		set
		{
			*(WorldController.SelectedTool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_tool)) = selectedTool;
		}
	}

	public unsafe PlayerData.InventoryItemType inventoryItemType
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryItemType);
			return *(PlayerData.InventoryItemType*)num;
		}
		set
		{
			*(PlayerData.InventoryItemType*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_inventoryItemType)) = inventoryItemType;
		}
	}

	static ActionBlockData()
	{
		Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ActionBlockData");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr);
		NativeFieldInfoPtr_blockType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr, "blockType");
		NativeFieldInfoPtr_tool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr, "tool");
		NativeFieldInfoPtr_inventoryItemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr, "inventoryItemType");
		NativeMethodInfoPtr_GetAsInventoryKey_Public_InventoryKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr, 100678774);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr, 100678775);
	}

	[CallerCount(0)]
	public unsafe PlayerData.InventoryKey GetAsInventoryKey()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAsInventoryKey_Public_InventoryKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(PlayerData.InventoryKey*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ActionBlockData()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActionBlockData>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		Unsafe.SkipInit(out IntPtr intPtr2);
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public ActionBlockData(IntPtr pointer)
		: base(pointer)
	{
	}
}
