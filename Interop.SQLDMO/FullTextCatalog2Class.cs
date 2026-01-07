using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001FD RID: 509
	[TypeLibType(2)]
	[Guid("100235C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class FullTextCatalog2Class : _FullTextCatalog2, FullTextCatalog2, _FullTextCatalog
	{
		// Token: 0x06002CF4 RID: 11508
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FullTextCatalog2Class();

		// Token: 0x17001660 RID: 5728
		// (get) Token: 0x06002CF5 RID: 11509
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06002CF6 RID: 11510
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001662 RID: 5730
		// (get) Token: 0x06002CF7 RID: 11511
		// (set) Token: 0x06002CF8 RID: 11512
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001663 RID: 5731
		// (get) Token: 0x06002CF9 RID: 11513
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001664 RID: 5732
		// (get) Token: 0x06002CFA RID: 11514
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001665 RID: 5733
		// (get) Token: 0x06002CFB RID: 11515
		// (set) Token: 0x06002CFC RID: 11516
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001666 RID: 5734
		// (get) Token: 0x06002CFD RID: 11517
		// (set) Token: 0x06002CFE RID: 11518
		[DispId(10)]
		public virtual extern string RootPath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06002CFF RID: 11519
		[DispId(11)]
		public virtual extern int ItemCount { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001668 RID: 5736
		// (get) Token: 0x06002D00 RID: 11520
		[DispId(12)]
		public virtual extern SQLDMO_FULLTEXTSTATUS_TYPE PopulateStatus { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001669 RID: 5737
		// (get) Token: 0x06002D01 RID: 11521
		[DispId(13)]
		public virtual extern int FullTextIndexSize { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700166A RID: 5738
		// (get) Token: 0x06002D02 RID: 11522
		[DispId(14)]
		public virtual extern int UniqueKeyCount { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06002D03 RID: 11523
		[DispId(15)]
		public virtual extern string PopulateCompletionDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x06002D04 RID: 11524
		[DispId(16)]
		public virtual extern int ErrorLogSize { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06002D05 RID: 11525
		[DispId(17)]
		public virtual extern bool HasFullTextIndexedTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002D06 RID: 11526
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002D07 RID: 11527
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06002D08 RID: 11528
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Stop();

		// Token: 0x06002D09 RID: 11529
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x06002D0A RID: 11530
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002D0B RID: 11531
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Rebuild();

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06002D0C RID: 11532
		[DispId(18)]
		public virtual extern int FullTextCatalogID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06002D0D RID: 11533
		[DispId(19)]
		public virtual extern int PopulateCompletionAge { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002D0E RID: 11534
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06002D0F RID: 11535
		public virtual extern Application _FullTextCatalog_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06002D10 RID: 11536
		public virtual extern _IVSQLDMOStdObject _FullTextCatalog_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06002D11 RID: 11537
		// (set) Token: 0x06002D12 RID: 11538
		public virtual extern int _FullTextCatalog_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06002D13 RID: 11539
		public virtual extern SQLDMO_OBJECT_TYPE _FullTextCatalog_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06002D14 RID: 11540
		public virtual extern Properties _FullTextCatalog_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06002D15 RID: 11541
		// (set) Token: 0x06002D16 RID: 11542
		public virtual extern string _FullTextCatalog_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06002D17 RID: 11543
		// (set) Token: 0x06002D18 RID: 11544
		public virtual extern string _FullTextCatalog_RootPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x06002D19 RID: 11545
		public virtual extern int _FullTextCatalog_ItemCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x06002D1A RID: 11546
		public virtual extern SQLDMO_FULLTEXTSTATUS_TYPE _FullTextCatalog_PopulateStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x06002D1B RID: 11547
		public virtual extern int _FullTextCatalog_FullTextIndexSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x06002D1C RID: 11548
		public virtual extern int _FullTextCatalog_UniqueKeyCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x06002D1D RID: 11549
		public virtual extern string _FullTextCatalog_PopulateCompletionDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x06002D1E RID: 11550
		public virtual extern int _FullTextCatalog_ErrorLogSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x06002D1F RID: 11551
		public virtual extern bool _FullTextCatalog_HasFullTextIndexedTables { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002D20 RID: 11552
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog_Remove();

		// Token: 0x06002D21 RID: 11553
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog_Start([In] SQLDMO_FULLTEXT_START_TYPE StartType);

		// Token: 0x06002D22 RID: 11554
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog_Stop();

		// Token: 0x06002D23 RID: 11555
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FullTextCatalog_GenerateSQL();

		// Token: 0x06002D24 RID: 11556
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FullTextCatalog_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002D25 RID: 11557
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FullTextCatalog_Rebuild();

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x06002D26 RID: 11558
		public virtual extern int _FullTextCatalog_FullTextCatalogID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06002D27 RID: 11559
		public virtual extern int _FullTextCatalog_PopulateCompletionAge { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
