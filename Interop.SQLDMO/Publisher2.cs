using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000201 RID: 513
	[TypeLibType(4288)]
	[Guid("10030C16-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Publisher2 : Publisher
	{
		// Token: 0x17001692 RID: 5778
		// (get) Token: 0x06002D4C RID: 11596
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06002D4D RID: 11597
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001694 RID: 5780
		// (get) Token: 0x06002D4E RID: 11598
		// (set) Token: 0x06002D4F RID: 11599
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001695 RID: 5781
		// (get) Token: 0x06002D50 RID: 11600
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001696 RID: 5782
		// (get) Token: 0x06002D51 RID: 11601
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001697 RID: 5783
		// (get) Token: 0x06002D52 RID: 11602
		[DispId(50)]
		RegisteredSubscribers RegisteredSubscribers { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002D53 RID: 11603
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06002D54 RID: 11604
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall();

		// Token: 0x06002D55 RID: 11605
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublications([In] SQLDMO_REPLICATION_TYPE ReplicationType, [MarshalAs(UnmanagedType.BStr)] [In] string Database, [MarshalAs(UnmanagedType.BStr)] [In] string AgentLogin, [In] bool bSecurityCheck);

		// Token: 0x06002D56 RID: 11606
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CleanUpAnonymousAgentInfo([MarshalAs(UnmanagedType.BStr)] [In] string bstrSubscriptionID, [In] SQLDMO_REPLICATION_TYPE ReplicationType);

		// Token: 0x06002D57 RID: 11607
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublications2([In] SQLDMO_REPLICATION_TYPE ReplicationType, [MarshalAs(UnmanagedType.BStr)] [In] string Database, [MarshalAs(UnmanagedType.BStr)] [In] string Publication, [MarshalAs(UnmanagedType.BStr)] [In] string AgentLogin, [In] bool bSecurityCheck);
	}
}
