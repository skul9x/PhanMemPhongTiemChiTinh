using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200023E RID: 574
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002441C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotCache
	{
		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x0600284A RID: 10314
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x0600284B RID: 10315
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x0600284C RID: 10316
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x0600284D RID: 10317
		// (set) Token: 0x0600284E RID: 10318
		[DispId(1427)]
		bool BackgroundQuery { [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1427)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x0600284F RID: 10319
		// (set) Token: 0x06002850 RID: 10320
		[DispId(1432)]
		object Connection { [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1432)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06002851 RID: 10321
		// (set) Token: 0x06002852 RID: 10322
		[DispId(1477)]
		bool EnableRefresh { [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1477)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06002853 RID: 10323
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06002854 RID: 10324
		[DispId(372)]
		int MemoryUsed { [DispId(372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06002855 RID: 10325
		// (set) Token: 0x06002856 RID: 10326
		[DispId(1428)]
		bool OptimizeCache { [DispId(1428)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1428)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06002857 RID: 10327
		[DispId(1478)]
		int RecordCount { [DispId(1478)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002858 RID: 10328
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06002859 RID: 10329
		[DispId(696)]
		DateTime RefreshDate { [DispId(696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x0600285A RID: 10330
		[DispId(697)]
		string RefreshName { [DispId(697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600285B RID: 10331
		// (set) Token: 0x0600285C RID: 10332
		[DispId(1479)]
		bool RefreshOnFileOpen { [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1479)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600285D RID: 10333
		// (set) Token: 0x0600285E RID: 10334
		[DispId(1480)]
		object Sql { [TypeLibFunc(64)] [DispId(1480)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1480)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x0600285F RID: 10335
		// (set) Token: 0x06002860 RID: 10336
		[DispId(1481)]
		bool SavePassword { [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1481)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06002861 RID: 10337
		// (set) Token: 0x06002862 RID: 10338
		[DispId(686)]
		object SourceData { [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06002863 RID: 10339
		// (set) Token: 0x06002864 RID: 10340
		[DispId(1829)]
		object CommandText { [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1829)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06002865 RID: 10341
		// (set) Token: 0x06002866 RID: 10342
		[DispId(1830)]
		XlCmdType CommandType { [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1830)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06002867 RID: 10343
		[DispId(1831)]
		XlQueryType QueryType { [DispId(1831)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06002868 RID: 10344
		// (set) Token: 0x06002869 RID: 10345
		[DispId(1832)]
		bool MaintainConnection { [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1832)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600286A RID: 10346
		// (set) Token: 0x0600286B RID: 10347
		[DispId(1833)]
		int RefreshPeriod { [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1833)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600286C RID: 10348
		// (set) Token: 0x0600286D RID: 10349
		[DispId(1165)]
		object Recordset { [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(1165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x0600286E RID: 10350
		[DispId(1834)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetTimer();

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x0600286F RID: 10351
		// (set) Token: 0x06002870 RID: 10352
		[DispId(1835)]
		object LocalConnection { [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1835)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002871 RID: 10353
		[DispId(1836)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable CreatePivotTable([MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06002872 RID: 10354
		// (set) Token: 0x06002873 RID: 10355
		[DispId(1837)]
		bool UseLocalConnection { [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1837)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06002874 RID: 10356
		[DispId(2074)]
		object ADOConnection { [DispId(2074)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06002875 RID: 10357
		[DispId(2075)]
		bool IsConnected { [DispId(2075)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002876 RID: 10358
		[DispId(2076)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MakeConnection();

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06002877 RID: 10359
		[DispId(2077)]
		bool OLAP { [DispId(2077)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x06002878 RID: 10360
		[DispId(685)]
		XlPivotTableSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06002879 RID: 10361
		// (set) Token: 0x0600287A RID: 10362
		[DispId(2078)]
		XlPivotTableMissingItems MissingItemsLimit { [DispId(2078)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2078)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600287B RID: 10363
		// (set) Token: 0x0600287C RID: 10364
		[DispId(2079)]
		string SourceConnectionFile { [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2079)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x0600287D RID: 10365
		[DispId(2080)]
		string SourceDataFile { [DispId(2080)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x0600287E RID: 10366
		// (set) Token: 0x0600287F RID: 10367
		[DispId(2081)]
		XlRobustConnect RobustConnect { [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2081)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002880 RID: 10368
		[DispId(2082)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SaveAsODC([MarshalAs(UnmanagedType.BStr)] [In] string ODCFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Keywords);

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06002881 RID: 10369
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [DispId(2544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06002882 RID: 10370
		[DispId(392)]
		XlPivotTableVersionList Version { [DispId(392)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x06002883 RID: 10371
		// (set) Token: 0x06002884 RID: 10372
		[DispId(2545)]
		bool UpgradeOnRefresh { [DispId(2545)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2545)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
