using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C4 RID: 196
	[ClassInterface(0)]
	[Guid("10020800-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class UserDefinedDatatypeClass : _UserDefinedDatatype, UserDefinedDatatype, _UserDefinedDatatype2
	{
		// Token: 0x06000A3A RID: 2618
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern UserDefinedDatatypeClass();

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000A3B RID: 2619
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000A3C RID: 2620
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000A3D RID: 2621
		// (set) Token: 0x06000A3E RID: 2622
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000A3F RID: 2623
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000A40 RID: 2624
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000A41 RID: 2625
		// (set) Token: 0x06000A42 RID: 2626
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000A43 RID: 2627
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000A44 RID: 2628
		// (set) Token: 0x06000A45 RID: 2629
		[DispId(15)]
		public virtual extern bool AllowNulls { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000A46 RID: 2630
		// (set) Token: 0x06000A47 RID: 2631
		[DispId(16)]
		public virtual extern string BaseType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000A48 RID: 2632
		// (set) Token: 0x06000A49 RID: 2633
		[DispId(17)]
		public virtual extern int Length { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000A4A RID: 2634
		// (set) Token: 0x06000A4B RID: 2635
		[DispId(18)]
		public virtual extern string Default { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000A4C RID: 2636
		// (set) Token: 0x06000A4D RID: 2637
		[DispId(19)]
		public virtual extern string Rule { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000A4E RID: 2638
		[DispId(20)]
		public virtual extern int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000A4F RID: 2639
		// (set) Token: 0x06000A50 RID: 2640
		[DispId(22)]
		public virtual extern int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000A51 RID: 2641
		// (set) Token: 0x06000A52 RID: 2642
		[DispId(23)]
		public virtual extern int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000A53 RID: 2643
		[DispId(24)]
		public virtual extern bool AllowIdentity { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A54 RID: 2644
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundColumns();

		// Token: 0x06000A55 RID: 2645
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000A56 RID: 2646
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000A57 RID: 2647
		[DispId(25)]
		public virtual extern bool IsVariableLength { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A58 RID: 2648
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000A59 RID: 2649
		[DispId(26)]
		public virtual extern int MaxSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000A5A RID: 2650
		[DispId(27)]
		public virtual extern string DefaultOwner { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000A5B RID: 2651
		[DispId(28)]
		public virtual extern string RuleOwner { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A5C RID: 2652
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000A5D RID: 2653
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000A5E RID: 2654
		public virtual extern Application _UserDefinedDatatype2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000A5F RID: 2655
		public virtual extern _IVSQLDMOStdObject _UserDefinedDatatype2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000A60 RID: 2656
		// (set) Token: 0x06000A61 RID: 2657
		public virtual extern int _UserDefinedDatatype2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000A62 RID: 2658
		public virtual extern SQLDMO_OBJECT_TYPE _UserDefinedDatatype2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000A63 RID: 2659
		public virtual extern Properties _UserDefinedDatatype2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000A64 RID: 2660
		// (set) Token: 0x06000A65 RID: 2661
		public virtual extern string _UserDefinedDatatype2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000A66 RID: 2662
		public virtual extern string _UserDefinedDatatype2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000A67 RID: 2663
		// (set) Token: 0x06000A68 RID: 2664
		public virtual extern bool _UserDefinedDatatype2_AllowNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000A69 RID: 2665
		// (set) Token: 0x06000A6A RID: 2666
		public virtual extern string _UserDefinedDatatype2_BaseType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000A6B RID: 2667
		// (set) Token: 0x06000A6C RID: 2668
		public virtual extern int _UserDefinedDatatype2_Length { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000A6D RID: 2669
		// (set) Token: 0x06000A6E RID: 2670
		public virtual extern string _UserDefinedDatatype2_Default { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000A6F RID: 2671
		// (set) Token: 0x06000A70 RID: 2672
		public virtual extern string _UserDefinedDatatype2_Rule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000A71 RID: 2673
		public virtual extern int _UserDefinedDatatype2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000A72 RID: 2674
		// (set) Token: 0x06000A73 RID: 2675
		public virtual extern int _UserDefinedDatatype2_NumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000A74 RID: 2676
		// (set) Token: 0x06000A75 RID: 2677
		public virtual extern int _UserDefinedDatatype2_NumericScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000A76 RID: 2678
		public virtual extern bool _UserDefinedDatatype2_AllowIdentity { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A77 RID: 2679
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _UserDefinedDatatype2_ListBoundColumns();

		// Token: 0x06000A78 RID: 2680
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype2_Remove();

		// Token: 0x06000A79 RID: 2681
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _UserDefinedDatatype2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000A7A RID: 2682
		public virtual extern bool _UserDefinedDatatype2_IsVariableLength { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000A7B RID: 2683
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _UserDefinedDatatype2_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000A7C RID: 2684
		public virtual extern int _UserDefinedDatatype2_MaxSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000A7D RID: 2685
		public virtual extern string _UserDefinedDatatype2_DefaultOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000A7E RID: 2686
		public virtual extern string _UserDefinedDatatype2_RuleOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000A7F RID: 2687
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype2_BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000A80 RID: 2688
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype2_BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000A81 RID: 2689
		public virtual extern string Collation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000A82 RID: 2690
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
