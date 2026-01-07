using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001CD RID: 461
	[Guid("100208C1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class UserDefinedDatatype2Class : _UserDefinedDatatype2, UserDefinedDatatype2, _UserDefinedDatatype
	{
		// Token: 0x060026A7 RID: 9895
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern UserDefinedDatatype2Class();

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x060026A8 RID: 9896
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x060026A9 RID: 9897
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x060026AA RID: 9898
		// (set) Token: 0x060026AB RID: 9899
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x060026AC RID: 9900
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060026AD RID: 9901
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060026AE RID: 9902
		// (set) Token: 0x060026AF RID: 9903
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060026B0 RID: 9904
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060026B1 RID: 9905
		// (set) Token: 0x060026B2 RID: 9906
		[DispId(15)]
		public virtual extern bool AllowNulls { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060026B3 RID: 9907
		// (set) Token: 0x060026B4 RID: 9908
		[DispId(16)]
		public virtual extern string BaseType { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060026B5 RID: 9909
		// (set) Token: 0x060026B6 RID: 9910
		[DispId(17)]
		public virtual extern int Length { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060026B7 RID: 9911
		// (set) Token: 0x060026B8 RID: 9912
		[DispId(18)]
		public virtual extern string Default { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x060026B9 RID: 9913
		// (set) Token: 0x060026BA RID: 9914
		[DispId(19)]
		public virtual extern string Rule { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060026BB RID: 9915
		[DispId(20)]
		public virtual extern int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060026BC RID: 9916
		// (set) Token: 0x060026BD RID: 9917
		[DispId(22)]
		public virtual extern int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060026BE RID: 9918
		// (set) Token: 0x060026BF RID: 9919
		[DispId(23)]
		public virtual extern int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060026C0 RID: 9920
		[DispId(24)]
		public virtual extern bool AllowIdentity { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060026C1 RID: 9921
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundColumns();

		// Token: 0x060026C2 RID: 9922
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060026C3 RID: 9923
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060026C4 RID: 9924
		[DispId(25)]
		public virtual extern bool IsVariableLength { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060026C5 RID: 9925
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060026C6 RID: 9926
		[DispId(26)]
		public virtual extern int MaxSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060026C7 RID: 9927
		[DispId(27)]
		public virtual extern string DefaultOwner { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060026C8 RID: 9928
		[DispId(28)]
		public virtual extern string RuleOwner { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060026C9 RID: 9929
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x060026CA RID: 9930
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060026CB RID: 9931
		[DispId(29)]
		public virtual extern string Collation { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060026CC RID: 9932
		[DispId(30)]
		public virtual extern bool IsDeleted { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060026CD RID: 9933
		public virtual extern Application _UserDefinedDatatype_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060026CE RID: 9934
		public virtual extern _IVSQLDMOStdObject _UserDefinedDatatype_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060026CF RID: 9935
		// (set) Token: 0x060026D0 RID: 9936
		public virtual extern int _UserDefinedDatatype_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060026D1 RID: 9937
		public virtual extern SQLDMO_OBJECT_TYPE _UserDefinedDatatype_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x060026D2 RID: 9938
		public virtual extern Properties _UserDefinedDatatype_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x060026D3 RID: 9939
		// (set) Token: 0x060026D4 RID: 9940
		public virtual extern string _UserDefinedDatatype_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x060026D5 RID: 9941
		public virtual extern string _UserDefinedDatatype_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x060026D6 RID: 9942
		// (set) Token: 0x060026D7 RID: 9943
		public virtual extern bool _UserDefinedDatatype_AllowNulls { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x060026D8 RID: 9944
		// (set) Token: 0x060026D9 RID: 9945
		public virtual extern string _UserDefinedDatatype_BaseType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x060026DA RID: 9946
		// (set) Token: 0x060026DB RID: 9947
		public virtual extern int _UserDefinedDatatype_Length { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x060026DC RID: 9948
		// (set) Token: 0x060026DD RID: 9949
		public virtual extern string _UserDefinedDatatype_Default { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x060026DE RID: 9950
		// (set) Token: 0x060026DF RID: 9951
		public virtual extern string _UserDefinedDatatype_Rule { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x060026E0 RID: 9952
		public virtual extern int _UserDefinedDatatype_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x060026E1 RID: 9953
		// (set) Token: 0x060026E2 RID: 9954
		public virtual extern int _UserDefinedDatatype_NumericPrecision { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x060026E3 RID: 9955
		// (set) Token: 0x060026E4 RID: 9956
		public virtual extern int _UserDefinedDatatype_NumericScale { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x060026E5 RID: 9957
		public virtual extern bool _UserDefinedDatatype_AllowIdentity { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060026E6 RID: 9958
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _UserDefinedDatatype_ListBoundColumns();

		// Token: 0x060026E7 RID: 9959
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype_Remove();

		// Token: 0x060026E8 RID: 9960
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _UserDefinedDatatype_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x060026E9 RID: 9961
		public virtual extern bool _UserDefinedDatatype_IsVariableLength { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060026EA RID: 9962
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _UserDefinedDatatype_GenerateSQL([MarshalAs(UnmanagedType.Interface)] [In] _Database pDB);

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x060026EB RID: 9963
		public virtual extern int _UserDefinedDatatype_MaxSize { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x060026EC RID: 9964
		public virtual extern string _UserDefinedDatatype_DefaultOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x060026ED RID: 9965
		public virtual extern string _UserDefinedDatatype_RuleOwner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060026EE RID: 9966
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype_BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x060026EF RID: 9967
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _UserDefinedDatatype_BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);
	}
}
