using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F8 RID: 504
	[TypeLibType(4112)]
	[Guid("0002448E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IODBCConnection
	{
		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x060021F6 RID: 8694
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x060021F7 RID: 8695
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x060021F8 RID: 8696
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x060021F9 RID: 8697
		// (set) Token: 0x060021FA RID: 8698
		[DispId(1427)]
		bool BackgroundQuery { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021FB RID: 8699
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelRefresh();

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x060021FC RID: 8700
		// (set) Token: 0x060021FD RID: 8701
		[DispId(1829)]
		object CommandText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x060021FE RID: 8702
		// (set) Token: 0x060021FF RID: 8703
		[DispId(1830)]
		XlCmdType CommandType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06002200 RID: 8704
		// (set) Token: 0x06002201 RID: 8705
		[DispId(1432)]
		object Connection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06002202 RID: 8706
		// (set) Token: 0x06002203 RID: 8707
		[DispId(1477)]
		bool EnableRefresh { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002204 RID: 8708
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06002205 RID: 8709
		[DispId(696)]
		DateTime RefreshDate { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06002206 RID: 8710
		[DispId(1587)]
		bool Refreshing { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06002207 RID: 8711
		// (set) Token: 0x06002208 RID: 8712
		[DispId(1479)]
		bool RefreshOnFileOpen { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06002209 RID: 8713
		// (set) Token: 0x0600220A RID: 8714
		[DispId(1833)]
		int RefreshPeriod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x0600220B RID: 8715
		// (set) Token: 0x0600220C RID: 8716
		[DispId(2081)]
		XlRobustConnect RobustConnect { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600220D RID: 8717
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x0600220E RID: 8718
		// (set) Token: 0x0600220F RID: 8719
		[DispId(1481)]
		bool SavePassword { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06002210 RID: 8720
		// (set) Token: 0x06002211 RID: 8721
		[DispId(2079)]
		string SourceConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06002212 RID: 8722
		// (set) Token: 0x06002213 RID: 8723
		[DispId(686)]
		object SourceData { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06002214 RID: 8724
		// (set) Token: 0x06002215 RID: 8725
		[DispId(2080)]
		string SourceDataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06002216 RID: 8726
		// (set) Token: 0x06002217 RID: 8727
		[DispId(2704)]
		XlCredentialsMethod ServerCredentialsMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06002218 RID: 8728
		// (set) Token: 0x06002219 RID: 8729
		[DispId(2705)]
		string ServerSSOApplicationID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x0600221A RID: 8730
		// (set) Token: 0x0600221B RID: 8731
		[DispId(2706)]
		bool AlwaysUseConnectionFile { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
