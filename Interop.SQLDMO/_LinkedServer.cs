using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B0 RID: 432
	[Guid("10023306-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _LinkedServer : _IVSQLDMOStdObject
	{
		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x0600219F RID: 8607
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x060021A0 RID: 8608
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x060021A1 RID: 8609
		// (set) Token: 0x060021A2 RID: 8610
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x060021A3 RID: 8611
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060021A4 RID: 8612
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060021A5 RID: 8613
		// (set) Token: 0x060021A6 RID: 8614
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060021A7 RID: 8615
		// (set) Token: 0x060021A8 RID: 8616
		[DispId(11)]
		string ProductName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060021A9 RID: 8617
		[DispId(12)]
		LinkedServerLogins LinkedServerLogins { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060021AA RID: 8618
		// (set) Token: 0x060021AB RID: 8619
		[DispId(13)]
		string ProviderName { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060021AC RID: 8620
		// (set) Token: 0x060021AD RID: 8621
		[DispId(14)]
		string DataSource { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060021AE RID: 8622
		// (set) Token: 0x060021AF RID: 8623
		[DispId(15)]
		string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x060021B0 RID: 8624
		// (set) Token: 0x060021B1 RID: 8625
		[DispId(16)]
		string ProviderString { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x060021B2 RID: 8626
		[DispId(17)]
		SQLDMO_SRVOPTION_TYPE Options { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060021B3 RID: 8627
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060021B4 RID: 8628
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060021B5 RID: 8629
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x060021B6 RID: 8630
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x060021B7 RID: 8631
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x060021B8 RID: 8632
		// (set) Token: 0x060021B9 RID: 8633
		[DispId(18)]
		string Catalog { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060021BA RID: 8634
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x060021BB RID: 8635
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x060021BC RID: 8636
		// (set) Token: 0x060021BD RID: 8637
		[DispId(19)]
		bool DropLogins { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
