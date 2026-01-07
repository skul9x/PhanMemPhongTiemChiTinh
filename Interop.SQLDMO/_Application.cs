using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000073 RID: 115
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("10020106-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Application : _IVSQLDMOStdObject
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3
		// (set) Token: 0x06000004 RID: 4
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000008 RID: 8
		[DispId(10)]
		string FullName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000009 RID: 9
		[DispId(11)]
		SQLServers SQLServers { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000A RID: 10
		[DispId(12)]
		string ODBCVersionString { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000B RID: 11
		[DispId(13)]
		int VersionMajor { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000C RID: 12
		[DispId(14)]
		int VersionMinor { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600000D RID: 13
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600000E RID: 14
		// (set) Token: 0x0600000F RID: 15
		[DispId(15)]
		string GroupRegistrationServer { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000010 RID: 16
		[DispId(16)]
		ServerGroups ServerGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000011 RID: 17
		[DispId(17)]
		int GroupRegistrationVersion { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000012 RID: 18
		[DispId(18)]
		int VersionBuild { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000013 RID: 19
		// (set) Token: 0x06000014 RID: 20
		[DispId(19)]
		bool UseCurrentUserServerGroups { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000015 RID: 21
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListAvailableSQLServers();

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000016 RID: 22
		// (set) Token: 0x06000017 RID: 23
		[DispId(20)]
		int BlockingTimeout { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000018 RID: 24
		// (set) Token: 0x06000019 RID: 25
		[DispId(21)]
		bool Use80RegistryLocation { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
