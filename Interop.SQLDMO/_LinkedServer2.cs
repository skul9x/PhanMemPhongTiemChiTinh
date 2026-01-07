using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B5 RID: 437
	[Guid("10023316-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _LinkedServer2 : _LinkedServer
	{
		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x060021E6 RID: 8678
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x060021E7 RID: 8679
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060021E8 RID: 8680
		// (set) Token: 0x060021E9 RID: 8681
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060021EA RID: 8682
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060021EB RID: 8683
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060021EC RID: 8684
		// (set) Token: 0x060021ED RID: 8685
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060021EE RID: 8686
		// (set) Token: 0x060021EF RID: 8687
		[DispId(11)]
		string ProductName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060021F0 RID: 8688
		[DispId(12)]
		LinkedServerLogins LinkedServerLogins { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060021F1 RID: 8689
		// (set) Token: 0x060021F2 RID: 8690
		[DispId(13)]
		string ProviderName { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060021F3 RID: 8691
		// (set) Token: 0x060021F4 RID: 8692
		[DispId(14)]
		string DataSource { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060021F5 RID: 8693
		// (set) Token: 0x060021F6 RID: 8694
		[DispId(15)]
		string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060021F7 RID: 8695
		// (set) Token: 0x060021F8 RID: 8696
		[DispId(16)]
		string ProviderString { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060021F9 RID: 8697
		[DispId(17)]
		SQLDMO_SRVOPTION_TYPE Options { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021FA RID: 8698
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060021FB RID: 8699
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060021FC RID: 8700
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060021FD RID: 8701
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060021FE RID: 8702
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060021FF RID: 8703
		// (set) Token: 0x06002200 RID: 8704
		[DispId(18)]
		string Catalog { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002201 RID: 8705
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x06002202 RID: 8706
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06002203 RID: 8707
		// (set) Token: 0x06002204 RID: 8708
		[DispId(19)]
		bool DropLogins { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06002205 RID: 8709
		// (set) Token: 0x06002206 RID: 8710
		[DispId(20)]
		string CollationName { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002207 RID: 8711
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002208 RID: 8712
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06002209 RID: 8713
		// (set) Token: 0x0600220A RID: 8714
		[DispId(21)]
		int ConnectTimeout { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x0600220B RID: 8715
		// (set) Token: 0x0600220C RID: 8716
		[DispId(22)]
		int QueryTimeout { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
