using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F0 RID: 496
	[Guid("10021CC1-E260-11CF-AE68-00AA004A34D5")]
	[ComSourceInterfaces("SQLDMO.BulkCopySink\0\0")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class BulkCopy2Class : _BulkCopy2, BulkCopy2, BulkCopySink_Event, _BulkCopy
	{
		// Token: 0x06002B32 RID: 11058
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern BulkCopy2Class();

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x06002B33 RID: 11059
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x06002B34 RID: 11060
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x06002B35 RID: 11061
		// (set) Token: 0x06002B36 RID: 11062
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x06002B37 RID: 11063
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06002B38 RID: 11064
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06002B39 RID: 11065
		// (set) Token: 0x06002B3A RID: 11066
		[DispId(10)]
		public virtual extern string DataFilePath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06002B3B RID: 11067
		// (set) Token: 0x06002B3C RID: 11068
		[DispId(11)]
		public virtual extern string FormatFilePath { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06002B3D RID: 11069
		// (set) Token: 0x06002B3E RID: 11070
		[DispId(12)]
		public virtual extern string ErrorFilePath { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06002B3F RID: 11071
		// (set) Token: 0x06002B40 RID: 11072
		[DispId(13)]
		public virtual extern string LogFilePath { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06002B41 RID: 11073
		// (set) Token: 0x06002B42 RID: 11074
		[DispId(14)]
		public virtual extern string ColumnDelimiter { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06002B43 RID: 11075
		// (set) Token: 0x06002B44 RID: 11076
		[DispId(15)]
		public virtual extern string RowDelimiter { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06002B45 RID: 11077
		// (set) Token: 0x06002B46 RID: 11078
		[DispId(16)]
		public virtual extern SQLDMO_DATAFILE_TYPE DataFileType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06002B47 RID: 11079
		// (set) Token: 0x06002B48 RID: 11080
		[DispId(17)]
		public virtual extern int FirstRow { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06002B49 RID: 11081
		// (set) Token: 0x06002B4A RID: 11082
		[DispId(18)]
		public virtual extern int LastRow { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06002B4B RID: 11083
		// (set) Token: 0x06002B4C RID: 11084
		[DispId(19)]
		public virtual extern int MaximumErrorsBeforeAbort { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06002B4D RID: 11085
		// (set) Token: 0x06002B4E RID: 11086
		[DispId(20)]
		public virtual extern bool IncludeIdentityValues { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06002B4F RID: 11087
		// (set) Token: 0x06002B50 RID: 11088
		[DispId(21)]
		public virtual extern int ImportRowsPerBatch { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06002B51 RID: 11089
		// (set) Token: 0x06002B52 RID: 11090
		[DispId(22)]
		public virtual extern bool UseBulkCopyOption { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06002B53 RID: 11091
		// (set) Token: 0x06002B54 RID: 11092
		[DispId(23)]
		public virtual extern bool SuspendIndexing { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06002B55 RID: 11093
		// (set) Token: 0x06002B56 RID: 11094
		[DispId(24)]
		public virtual extern bool TruncateLog { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06002B57 RID: 11095
		// (set) Token: 0x06002B58 RID: 11096
		[DispId(25)]
		public virtual extern bool UseExistingConnection { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002B59 RID: 11097
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06002B5A RID: 11098
		// (set) Token: 0x06002B5B RID: 11099
		[DispId(26)]
		public virtual extern bool Use6xCompatible { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x06002B5C RID: 11100
		[DispId(27)]
		public virtual extern int CodePage { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002B5D RID: 11101
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x06002B5E RID: 11102
		// (set) Token: 0x06002B5F RID: 11103
		[DispId(28)]
		public virtual extern bool UseServerSideBCP { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x06002B60 RID: 11104
		// (set) Token: 0x06002B61 RID: 11105
		[DispId(29)]
		public virtual extern SQLDMO_SERVERBCP_DATAFILE_TYPE ServerBCPDataFileType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06002B62 RID: 11106
		// (set) Token: 0x06002B63 RID: 11107
		[DispId(30)]
		public virtual extern bool ServerBCPKeepIdentity { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06002B64 RID: 11108
		// (set) Token: 0x06002B65 RID: 11109
		[DispId(31)]
		public virtual extern bool ServerBCPKeepNulls { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06002B66 RID: 11110
		// (set) Token: 0x06002B67 RID: 11111
		[DispId(32)]
		public virtual extern bool ExportWideChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06002B68 RID: 11112
		// (set) Token: 0x06002B69 RID: 11113
		[DispId(33)]
		public virtual extern bool TableLock { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06002B6A RID: 11114
		public virtual extern Application _BulkCopy_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x06002B6B RID: 11115
		public virtual extern _IVSQLDMOStdObject _BulkCopy_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x06002B6C RID: 11116
		// (set) Token: 0x06002B6D RID: 11117
		public virtual extern int _BulkCopy_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x06002B6E RID: 11118
		public virtual extern SQLDMO_OBJECT_TYPE _BulkCopy_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06002B6F RID: 11119
		public virtual extern Properties _BulkCopy_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x06002B70 RID: 11120
		// (set) Token: 0x06002B71 RID: 11121
		public virtual extern string _BulkCopy_DataFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x06002B72 RID: 11122
		// (set) Token: 0x06002B73 RID: 11123
		public virtual extern string _BulkCopy_FormatFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x06002B74 RID: 11124
		// (set) Token: 0x06002B75 RID: 11125
		public virtual extern string _BulkCopy_ErrorFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x06002B76 RID: 11126
		// (set) Token: 0x06002B77 RID: 11127
		public virtual extern string _BulkCopy_LogFilePath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x06002B78 RID: 11128
		// (set) Token: 0x06002B79 RID: 11129
		public virtual extern string _BulkCopy_ColumnDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x06002B7A RID: 11130
		// (set) Token: 0x06002B7B RID: 11131
		public virtual extern string _BulkCopy_RowDelimiter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x06002B7C RID: 11132
		// (set) Token: 0x06002B7D RID: 11133
		public virtual extern SQLDMO_DATAFILE_TYPE _BulkCopy_DataFileType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x06002B7E RID: 11134
		// (set) Token: 0x06002B7F RID: 11135
		public virtual extern int _BulkCopy_FirstRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x06002B80 RID: 11136
		// (set) Token: 0x06002B81 RID: 11137
		public virtual extern int _BulkCopy_LastRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x06002B82 RID: 11138
		// (set) Token: 0x06002B83 RID: 11139
		public virtual extern int _BulkCopy_MaximumErrorsBeforeAbort { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x06002B84 RID: 11140
		// (set) Token: 0x06002B85 RID: 11141
		public virtual extern bool _BulkCopy_IncludeIdentityValues { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06002B86 RID: 11142
		// (set) Token: 0x06002B87 RID: 11143
		public virtual extern int _BulkCopy_ImportRowsPerBatch { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06002B88 RID: 11144
		// (set) Token: 0x06002B89 RID: 11145
		public virtual extern bool _BulkCopy_UseBulkCopyOption { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06002B8A RID: 11146
		// (set) Token: 0x06002B8B RID: 11147
		public virtual extern bool _BulkCopy_SuspendIndexing { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06002B8C RID: 11148
		// (set) Token: 0x06002B8D RID: 11149
		public virtual extern bool _BulkCopy_TruncateLog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x06002B8E RID: 11150
		// (set) Token: 0x06002B8F RID: 11151
		public virtual extern bool _BulkCopy_UseExistingConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002B90 RID: 11152
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _BulkCopy_Abort();

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x06002B91 RID: 11153
		// (set) Token: 0x06002B92 RID: 11154
		public virtual extern bool _BulkCopy_Use6xCompatible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x06002B93 RID: 11155
		public virtual extern int _BulkCopy_CodePage { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002B94 RID: 11156
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _BulkCopy_SetCodePage([In] SQLDMO_BCP_CODEPAGE_TYPE lNew, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserCodePage);

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x06002B95 RID: 11157
		// (set) Token: 0x06002B96 RID: 11158
		public virtual extern bool _BulkCopy_UseServerSideBCP { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06002B97 RID: 11159
		// (set) Token: 0x06002B98 RID: 11160
		public virtual extern SQLDMO_SERVERBCP_DATAFILE_TYPE _BulkCopy_ServerBCPDataFileType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06002B99 RID: 11161
		// (set) Token: 0x06002B9A RID: 11162
		public virtual extern bool _BulkCopy_ServerBCPKeepIdentity { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06002B9B RID: 11163
		// (set) Token: 0x06002B9C RID: 11164
		public virtual extern bool _BulkCopy_ServerBCPKeepNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06002B9D RID: 11165
		// (set) Token: 0x06002B9E RID: 11166
		public virtual extern bool _BulkCopy_ExportWideChar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06002B9F RID: 11167
		// (remove) Token: 0x06002BA0 RID: 11168
		public virtual extern event BulkCopySink_RowsCopiedEventHandler RowsCopied;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002BA1 RID: 11169
		// (remove) Token: 0x06002BA2 RID: 11170
		public virtual extern event BulkCopySink_BatchImportedEventHandler BatchImported;
	}
}
