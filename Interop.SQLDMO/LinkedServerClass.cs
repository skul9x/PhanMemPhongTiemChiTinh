using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001AE RID: 430
	[Guid("10023300-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class LinkedServerClass : _LinkedServer, LinkedServer, _LinkedServer2
	{
		// Token: 0x06002158 RID: 8536
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LinkedServerClass();

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06002159 RID: 8537
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x0600215A RID: 8538
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x0600215B RID: 8539
		// (set) Token: 0x0600215C RID: 8540
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x0600215D RID: 8541
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600215E RID: 8542
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600215F RID: 8543
		// (set) Token: 0x06002160 RID: 8544
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06002161 RID: 8545
		// (set) Token: 0x06002162 RID: 8546
		[DispId(11)]
		public virtual extern string ProductName { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06002163 RID: 8547
		[DispId(12)]
		public virtual extern LinkedServerLogins LinkedServerLogins { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06002164 RID: 8548
		// (set) Token: 0x06002165 RID: 8549
		[DispId(13)]
		public virtual extern string ProviderName { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06002166 RID: 8550
		// (set) Token: 0x06002167 RID: 8551
		[DispId(14)]
		public virtual extern string DataSource { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06002168 RID: 8552
		// (set) Token: 0x06002169 RID: 8553
		[DispId(15)]
		public virtual extern string Location { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x0600216A RID: 8554
		// (set) Token: 0x0600216B RID: 8555
		[DispId(16)]
		public virtual extern string ProviderString { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x0600216C RID: 8556
		[DispId(17)]
		public virtual extern SQLDMO_SRVOPTION_TYPE Options { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600216D RID: 8557
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600216E RID: 8558
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600216F RID: 8559
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x06002170 RID: 8560
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002171 RID: 8561
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06002172 RID: 8562
		// (set) Token: 0x06002173 RID: 8563
		[DispId(18)]
		public virtual extern string Catalog { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002174 RID: 8564
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x06002175 RID: 8565
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06002176 RID: 8566
		// (set) Token: 0x06002177 RID: 8567
		[DispId(19)]
		public virtual extern bool DropLogins { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06002178 RID: 8568
		public virtual extern Application _LinkedServer2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06002179 RID: 8569
		public virtual extern _IVSQLDMOStdObject _LinkedServer2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x0600217A RID: 8570
		// (set) Token: 0x0600217B RID: 8571
		public virtual extern int _LinkedServer2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x0600217C RID: 8572
		public virtual extern SQLDMO_OBJECT_TYPE _LinkedServer2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x0600217D RID: 8573
		public virtual extern Properties _LinkedServer2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x0600217E RID: 8574
		// (set) Token: 0x0600217F RID: 8575
		public virtual extern string _LinkedServer2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x06002180 RID: 8576
		// (set) Token: 0x06002181 RID: 8577
		public virtual extern string _LinkedServer2_ProductName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06002182 RID: 8578
		public virtual extern LinkedServerLogins _LinkedServer2_LinkedServerLogins { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06002183 RID: 8579
		// (set) Token: 0x06002184 RID: 8580
		public virtual extern string _LinkedServer2_ProviderName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06002185 RID: 8581
		// (set) Token: 0x06002186 RID: 8582
		public virtual extern string _LinkedServer2_DataSource { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06002187 RID: 8583
		// (set) Token: 0x06002188 RID: 8584
		public virtual extern string _LinkedServer2_Location { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06002189 RID: 8585
		// (set) Token: 0x0600218A RID: 8586
		public virtual extern string _LinkedServer2_ProviderString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x0600218B RID: 8587
		public virtual extern SQLDMO_SRVOPTION_TYPE _LinkedServer2_Options { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600218C RID: 8588
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer2_Remove();

		// Token: 0x0600218D RID: 8589
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer2_ExecuteImmediate([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600218E RID: 8590
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer2_ExecuteWithResults([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600218F RID: 8591
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer2_ExecuteWithResultsAndMessages([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length, [MarshalAs(UnmanagedType.BStr)] [Optional] out string Messages);

		// Token: 0x06002190 RID: 8592
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _LinkedServer2_SetOptions([In] SQLDMO_SRVOPTION_TYPE Options, [In] bool Setting);

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06002191 RID: 8593
		// (set) Token: 0x06002192 RID: 8594
		public virtual extern string _LinkedServer2_Catalog { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002193 RID: 8595
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer2_EnumTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableType);

		// Token: 0x06002194 RID: 8596
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _LinkedServer2_EnumColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SchemaName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CatalogName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnName);

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x06002195 RID: 8597
		// (set) Token: 0x06002196 RID: 8598
		public virtual extern bool _LinkedServer2_DropLogins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x06002197 RID: 8599
		// (set) Token: 0x06002198 RID: 8600
		public virtual extern string CollationName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002199 RID: 8601
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults ExecuteWithResultsAndMessages2([MarshalAs(UnmanagedType.BStr)] [In] string Command, [MarshalAs(UnmanagedType.BStr)] out string Messages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x0600219A RID: 8602
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x0600219B RID: 8603
		// (set) Token: 0x0600219C RID: 8604
		public virtual extern int ConnectTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x0600219D RID: 8605
		// (set) Token: 0x0600219E RID: 8606
		public virtual extern int QueryTimeout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
