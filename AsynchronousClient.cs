using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Sockets;
using Il2CppSystem.Threading;

public class AsynchronousClient : Il2CppSystem.Object
{
	private static readonly System.IntPtr NativeFieldInfoPtr_serverReconnectAddress;

	private static readonly System.IntPtr NativeFieldInfoPtr_serverAddress;

	private static readonly System.IntPtr NativeFieldInfoPtr_port;

	private static readonly System.IntPtr NativeFieldInfoPtr_connectDone;

	private static readonly System.IntPtr NativeFieldInfoPtr_socket;

	private static readonly System.IntPtr NativeFieldInfoPtr_sendLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_socketLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_packetsLock;

	private static readonly System.IntPtr NativeFieldInfoPtr_connected;

	private static readonly System.IntPtr NativeFieldInfoPtr_maintenanceStartTime;

	private static readonly System.IntPtr NativeFieldInfoPtr_maintenanceIsStarting;

	private static readonly System.IntPtr NativeFieldInfoPtr_packetsForNetworkClient;

	private static readonly System.IntPtr NativeFieldInfoPtr_useEncryption;

	private static readonly System.IntPtr NativeFieldInfoPtr_ourPrivateRSAKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_commonAESKey;

	private static readonly System.IntPtr NativeFieldInfoPtr_commonAESIV;

	private static readonly System.IntPtr NativeFieldInfoPtr_reconnectTimeoutInSeconds;

	private static readonly System.IntPtr NativeMethodInfoPtr_StartClient_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CreateSocket_Private_Boolean_AddressFamily_IPAddress_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ConnectCallback_Private_Void_IAsyncResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Receive_Private_Static_Void_Socket_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_ReceiveMessageCallback_Private_Static_Void_IAsyncResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendMessages_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_SendCallback_Private_Static_Void_IAsyncResult_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckSocketConnection_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CloseConnection_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_DetectNetworkChange_Public_Void_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_CheckIfThereArePacketsForClient_Public_Boolean_0;

	private static readonly System.IntPtr NativeMethodInfoPtr_GetAndConsumeFirstPacketForClient_Public_Il2CppStructArray_1_Byte_0;

	private static readonly System.IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	public unsafe static string serverReconnectAddress
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_serverReconnectAddress, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_serverReconnectAddress, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static string serverAddress
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_serverAddress, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_serverAddress, (void*)IL2CPP.ManagedStringToIl2Cpp(text));
		}
	}

	public unsafe static int port
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_port, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_port, (void*)(&num));
		}
	}

	public unsafe static ManualResetEvent connectDone
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_connectDone, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_connectDone, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)manualResetEvent));
		}
	}

	public unsafe Socket socket
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_socket);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Socket>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_socket)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)socket));
		}
	}

	public unsafe Il2CppSystem.Object sendLock
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendLock);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_sendLock)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe static Il2CppSystem.Object socketLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_socketLock, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_socketLock, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe static Il2CppSystem.Object packetsLock
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_packetsLock, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_packetsLock, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)obj));
		}
	}

	public unsafe bool connected
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_connected);
			return *(bool*)num;
		}
		set
		{
			*(bool*)((nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_connected)) = flag;
		}
	}

	public unsafe static Il2CppSystem.DateTime maintenanceStartTime
	{
		get
		{
			Unsafe.SkipInit(out Il2CppSystem.DateTime result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maintenanceStartTime, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maintenanceStartTime, (void*)(&dateTime));
		}
	}

	public unsafe static bool maintenanceIsStarting
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_maintenanceIsStarting, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_maintenanceIsStarting, (void*)(&flag));
		}
	}

	public unsafe static List<Il2CppStructArray<byte>> packetsForNetworkClient
	{
		get
		{
			Unsafe.SkipInit(out System.IntPtr intPtr);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_packetsForNetworkClient, (void*)(&intPtr));
			System.IntPtr intPtr2 = intPtr;
			return (intPtr2 != (System.IntPtr)0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<byte>>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_packetsForNetworkClient, (void*)IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)list));
		}
	}

	public unsafe static bool useEncryption
	{
		get
		{
			Unsafe.SkipInit(out bool result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_useEncryption, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_useEncryption, (void*)(&flag));
		}
	}

	public unsafe Il2CppStructArray<byte> ourPrivateRSAKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ourPrivateRSAKey);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_ourPrivateRSAKey)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<byte> commonAESKey
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_commonAESKey);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_commonAESKey)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe Il2CppStructArray<byte> commonAESIV
	{
		get
		{
			nint num = (nint)IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this) + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_commonAESIV);
			System.IntPtr intPtr = *(System.IntPtr*)num;
			return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
		}
		set
		{
			System.IntPtr num = IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(num, (System.IntPtr)((nint)num + (int)IL2CPP.il2cpp_field_get_offset(NativeFieldInfoPtr_commonAESIV)), IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)val));
		}
	}

	public unsafe static int reconnectTimeoutInSeconds
	{
		get
		{
			Unsafe.SkipInit(out int result);
			IL2CPP.il2cpp_field_static_get_value(NativeFieldInfoPtr_reconnectTimeoutInSeconds, (void*)(&result));
			return result;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeFieldInfoPtr_reconnectTimeoutInSeconds, (void*)(&num));
		}
	}

	static AsynchronousClient()
	{
		Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AsynchronousClient");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr);
		NativeFieldInfoPtr_serverReconnectAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "serverReconnectAddress");
		NativeFieldInfoPtr_serverAddress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "serverAddress");
		NativeFieldInfoPtr_port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "port");
		NativeFieldInfoPtr_connectDone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "connectDone");
		NativeFieldInfoPtr_socket = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "socket");
		NativeFieldInfoPtr_sendLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "sendLock");
		NativeFieldInfoPtr_socketLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "socketLock");
		NativeFieldInfoPtr_packetsLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "packetsLock");
		NativeFieldInfoPtr_connected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "connected");
		NativeFieldInfoPtr_maintenanceStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "maintenanceStartTime");
		NativeFieldInfoPtr_maintenanceIsStarting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "maintenanceIsStarting");
		NativeFieldInfoPtr_packetsForNetworkClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "packetsForNetworkClient");
		NativeFieldInfoPtr_useEncryption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "useEncryption");
		NativeFieldInfoPtr_ourPrivateRSAKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "ourPrivateRSAKey");
		NativeFieldInfoPtr_commonAESKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "commonAESKey");
		NativeFieldInfoPtr_commonAESIV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "commonAESIV");
		NativeFieldInfoPtr_reconnectTimeoutInSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, "reconnectTimeoutInSeconds");
		NativeMethodInfoPtr_StartClient_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676261);
		NativeMethodInfoPtr_CreateSocket_Private_Boolean_AddressFamily_IPAddress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676262);
		NativeMethodInfoPtr_ConnectCallback_Private_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676263);
		NativeMethodInfoPtr_Receive_Private_Static_Void_Socket_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676264);
		NativeMethodInfoPtr_ReceiveMessageCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676265);
		NativeMethodInfoPtr_SendMessages_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676266);
		NativeMethodInfoPtr_SendCallback_Private_Static_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676267);
		NativeMethodInfoPtr_CheckSocketConnection_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676268);
		NativeMethodInfoPtr_CloseConnection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676269);
		NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676270);
		NativeMethodInfoPtr_DetectNetworkChange_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676271);
		NativeMethodInfoPtr_CheckIfThereArePacketsForClient_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676272);
		NativeMethodInfoPtr_GetAndConsumeFirstPacketForClient_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676273);
		NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr, 100676274);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 204967, RefRangeEnd = 204968, XrefRangeStart = 204948, XrefRangeEnd = 204967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool StartClient()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_StartClient_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205003, RefRangeEnd = 205004, XrefRangeStart = 204968, XrefRangeEnd = 205003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CreateSocket(AddressFamily addressFamily, IPAddress ipAddress)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[2];
		*ptr = (nint)(&addressFamily);
		*(System.IntPtr*)((byte*)ptr + checked((nuint)1u * unchecked((nuint)sizeof(System.IntPtr)))) = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ipAddress);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CreateSocket_Private_Boolean_AddressFamily_IPAddress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 205004, XrefRangeEnd = 205027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ConnectCallback(Il2CppSystem.IAsyncResult ar)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ar);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ConnectCallback_Private_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205053, RefRangeEnd = 205054, XrefRangeStart = 205027, XrefRangeEnd = 205053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Receive(Socket client)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)client);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Receive_Private_Static_Void_Socket_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 205054, XrefRangeEnd = 205121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ReceiveMessageCallback(Il2CppSystem.IAsyncResult ar)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ar);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_ReceiveMessageCallback_Private_Static_Void_IAsyncResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205176, RefRangeEnd = 205177, XrefRangeStart = 205121, XrefRangeEnd = 205176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SendMessages()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendMessages_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 205177, XrefRangeEnd = 205216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendCallback(Il2CppSystem.IAsyncResult ar)
	{
		System.IntPtr* ptr = stackalloc System.IntPtr[1];
		*ptr = IL2CPP.Il2CppObjectBaseToPtr((Il2CppObjectBase)(object)ar);
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_SendCallback_Private_Static_Void_IAsyncResult_0, (System.IntPtr)0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 205258, RefRangeEnd = 205260, XrefRangeStart = 205216, XrefRangeEnd = 205258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckSocketConnection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckSocketConnection_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 205263, RefRangeEnd = 205268, XrefRangeStart = 205260, XrefRangeEnd = 205263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CloseConnection()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CloseConnection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 205268, XrefRangeEnd = 205276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Dispose()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205306, RefRangeEnd = 205307, XrefRangeStart = 205276, XrefRangeEnd = 205306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DetectNetworkChange()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_DetectNetworkChange_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205319, RefRangeEnd = 205320, XrefRangeStart = 205307, XrefRangeEnd = 205319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CheckIfThereArePacketsForClient()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_CheckIfThereArePacketsForClient_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *(bool*)IL2CPP.il2cpp_object_unbox(intPtr);
	}

	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 205335, RefRangeEnd = 205336, XrefRangeStart = 205320, XrefRangeEnd = 205335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetAndConsumeFirstPacketForClient()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this);
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr_GetAndConsumeFirstPacketForClient_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return (intPtr != (System.IntPtr)0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr) : null;
	}

	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 205336, XrefRangeEnd = 205339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AsynchronousClient()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsynchronousClient>.NativeClassPtr))
	{
		System.IntPtr* ptr = null;
		Unsafe.SkipInit(out System.IntPtr intPtr2);
		System.IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull((Il2CppObjectBase)(object)this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	public AsynchronousClient(System.IntPtr pointer)
		: base(pointer)
	{
	}
}
