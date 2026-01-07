using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000101 RID: 257
	[TypeLibType(4288)]
	[Guid("10022A06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface IntegratedSecurity : _IVSQLDMOStdObject
	{
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000FC9 RID: 4041
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000FCA RID: 4042
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06000FCB RID: 4043
		// (set) Token: 0x06000FCC RID: 4044
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06000FCD RID: 4045
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06000FCE RID: 4046
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06000FCF RID: 4047
		// (set) Token: 0x06000FD0 RID: 4048
		[DispId(10)]
		string MapUnderscore { [DispId(10)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06000FD1 RID: 4049
		// (set) Token: 0x06000FD2 RID: 4050
		[DispId(11)]
		string MapDollarSign { [DispId(11)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000FD3 RID: 4051
		// (set) Token: 0x06000FD4 RID: 4052
		[DispId(12)]
		string MapPoundSign { [DispId(12)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000FD5 RID: 4053
		// (set) Token: 0x06000FD6 RID: 4054
		[DispId(13)]
		SQLDMO_SECURITY_TYPE SecurityMode { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000FD7 RID: 4055
		// (set) Token: 0x06000FD8 RID: 4056
		[DispId(14)]
		string DefaultLogin { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000FD9 RID: 4057
		// (set) Token: 0x06000FDA RID: 4058
		[DispId(15)]
		bool ImpersonateClient { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000FDB RID: 4059
		// (set) Token: 0x06000FDC RID: 4060
		[DispId(16)]
		string DefaultDomain { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000FDD RID: 4061
		// (set) Token: 0x06000FDE RID: 4062
		[DispId(17)]
		SQLDMO_AUDIT_TYPE AuditLevel { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06000FDF RID: 4063
		// (set) Token: 0x06000FE0 RID: 4064
		[DispId(18)]
		bool SetHostName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FE1 RID: 4065
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
