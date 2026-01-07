using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000074 RID: 116
	[Guid("10020100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(11)]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[ComImport]
	public class ApplicationClass : _Application, Application
	{
		// Token: 0x0600001A RID: 26
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001B RID: 27
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001C RID: 28
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001D RID: 29
		// (set) Token: 0x0600001E RID: 30
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001F RID: 31
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000020 RID: 32
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000021 RID: 33
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000022 RID: 34
		[DispId(10)]
		public virtual extern string FullName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000023 RID: 35
		[DispId(11)]
		public virtual extern SQLServers SQLServers { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000024 RID: 36
		[DispId(12)]
		public virtual extern string ODBCVersionString { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000025 RID: 37
		[DispId(13)]
		public virtual extern int VersionMajor { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000026 RID: 38
		[DispId(14)]
		public virtual extern int VersionMinor { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000027 RID: 39
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit();

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000028 RID: 40
		// (set) Token: 0x06000029 RID: 41
		[DispId(15)]
		public virtual extern string GroupRegistrationServer { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002A RID: 42
		[DispId(16)]
		public virtual extern ServerGroups ServerGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600002B RID: 43
		[DispId(17)]
		public virtual extern int GroupRegistrationVersion { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600002C RID: 44
		[DispId(18)]
		public virtual extern int VersionBuild { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600002D RID: 45
		// (set) Token: 0x0600002E RID: 46
		[DispId(19)]
		public virtual extern bool UseCurrentUserServerGroups { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600002F RID: 47
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListAvailableSQLServers();

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000030 RID: 48
		// (set) Token: 0x06000031 RID: 49
		[DispId(20)]
		public virtual extern int BlockingTimeout { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000032 RID: 50
		// (set) Token: 0x06000033 RID: 51
		[DispId(21)]
		public virtual extern bool Use80RegistryLocation { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
