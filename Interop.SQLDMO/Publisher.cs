using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200014E RID: 334
	[TypeLibType(4288)]
	[Guid("10030C06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Publisher : _IVSQLDMOStdObject
	{
		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001608 RID: 5640
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001609 RID: 5641
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x0600160A RID: 5642
		// (set) Token: 0x0600160B RID: 5643
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x0600160C RID: 5644
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600160D RID: 5645
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600160E RID: 5646
		[DispId(50)]
		RegisteredSubscribers RegisteredSubscribers { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600160F RID: 5647
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001610 RID: 5648
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Uninstall();

		// Token: 0x06001611 RID: 5649
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublications([In] SQLDMO_REPLICATION_TYPE ReplicationType, [MarshalAs(UnmanagedType.BStr)] [In] string Database, [MarshalAs(UnmanagedType.BStr)] [In] string AgentLogin, [In] bool bSecurityCheck);
	}
}
