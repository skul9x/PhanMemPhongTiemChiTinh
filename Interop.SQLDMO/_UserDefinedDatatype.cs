using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C6 RID: 198
	[TypeLibType(4288)]
	[Guid("10020806-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _UserDefinedDatatype : _IVSQLDMOStdObject
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000A83 RID: 2691
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000A84 RID: 2692
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000A85 RID: 2693
		// (set) Token: 0x06000A86 RID: 2694
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000A87 RID: 2695
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000A88 RID: 2696
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000A89 RID: 2697
		// (set) Token: 0x06000A8A RID: 2698
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000A8B RID: 2699
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000A8C RID: 2700
		// (set) Token: 0x06000A8D RID: 2701
		[DispId(15)]
		bool AllowNulls { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000A8E RID: 2702
		// (set) Token: 0x06000A8F RID: 2703
		[DispId(16)]
		string BaseType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000A90 RID: 2704
		// (set) Token: 0x06000A91 RID: 2705
		[DispId(17)]
		int Length { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000A92 RID: 2706
		// (set) Token: 0x06000A93 RID: 2707
		[DispId(18)]
		string Default { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000A94 RID: 2708
		// (set) Token: 0x06000A95 RID: 2709
		[DispId(19)]
		string Rule { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000A96 RID: 2710
		[DispId(20)]
		int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000A97 RID: 2711
		// (set) Token: 0x06000A98 RID: 2712
		[DispId(22)]
		int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000A99 RID: 2713
		// (set) Token: 0x06000A9A RID: 2714
		[DispId(23)]
		int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000A9B RID: 2715
		[DispId(24)]
		bool AllowIdentity { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A9C RID: 2716
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundColumns();

		// Token: 0x06000A9D RID: 2717
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000A9E RID: 2718
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000A9F RID: 2719
		[DispId(25)]
		bool IsVariableLength { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000AA0 RID: 2720
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000AA1 RID: 2721
		[DispId(26)]
		int MaxSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000AA2 RID: 2722
		[DispId(27)]
		string DefaultOwner { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000AA3 RID: 2723
		[DispId(28)]
		string RuleOwner { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000AA4 RID: 2724
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000AA5 RID: 2725
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);
	}
}
