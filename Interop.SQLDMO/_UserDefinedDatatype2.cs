using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C7 RID: 199
	[TypeLibType(4288)]
	[Guid("10020816-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _UserDefinedDatatype2 : _UserDefinedDatatype
	{
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000AA6 RID: 2726
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000AA7 RID: 2727
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000AA8 RID: 2728
		// (set) Token: 0x06000AA9 RID: 2729
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000AAA RID: 2730
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000AAB RID: 2731
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000AAC RID: 2732
		// (set) Token: 0x06000AAD RID: 2733
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000AAE RID: 2734
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000AAF RID: 2735
		// (set) Token: 0x06000AB0 RID: 2736
		[DispId(15)]
		bool AllowNulls { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000AB1 RID: 2737
		// (set) Token: 0x06000AB2 RID: 2738
		[DispId(16)]
		string BaseType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000AB3 RID: 2739
		// (set) Token: 0x06000AB4 RID: 2740
		[DispId(17)]
		int Length { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000AB5 RID: 2741
		// (set) Token: 0x06000AB6 RID: 2742
		[DispId(18)]
		string Default { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000AB7 RID: 2743
		// (set) Token: 0x06000AB8 RID: 2744
		[DispId(19)]
		string Rule { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000AB9 RID: 2745
		[DispId(20)]
		int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000ABA RID: 2746
		// (set) Token: 0x06000ABB RID: 2747
		[DispId(22)]
		int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000ABC RID: 2748
		// (set) Token: 0x06000ABD RID: 2749
		[DispId(23)]
		int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000ABE RID: 2750
		[DispId(24)]
		bool AllowIdentity { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000ABF RID: 2751
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundColumns();

		// Token: 0x06000AC0 RID: 2752
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000AC1 RID: 2753
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000AC2 RID: 2754
		[DispId(25)]
		bool IsVariableLength { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000AC3 RID: 2755
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000AC4 RID: 2756
		[DispId(26)]
		int MaxSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000AC5 RID: 2757
		[DispId(27)]
		string DefaultOwner { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000AC6 RID: 2758
		[DispId(28)]
		string RuleOwner { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000AC7 RID: 2759
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000AC8 RID: 2760
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000AC9 RID: 2761
		[DispId(29)]
		string Collation { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000ACA RID: 2762
		[DispId(30)]
		bool IsDeleted { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
