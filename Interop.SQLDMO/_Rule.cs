using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000C1 RID: 193
	[Guid("10020A06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Rule : _IVSQLDMOStdObject
	{
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000A01 RID: 2561
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000A02 RID: 2562
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000A03 RID: 2563
		// (set) Token: 0x06000A04 RID: 2564
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000A05 RID: 2565
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000A06 RID: 2566
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000A07 RID: 2567
		// (set) Token: 0x06000A08 RID: 2568
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000A09 RID: 2569
		// (set) Token: 0x06000A0A RID: 2570
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000A0B RID: 2571
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000A0C RID: 2572
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000A0D RID: 2573
		// (set) Token: 0x06000A0E RID: 2574
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000A0F RID: 2575
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000A10 RID: 2576
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000A11 RID: 2577
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06000A12 RID: 2578
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06000A13 RID: 2579
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundColumns();

		// Token: 0x06000A14 RID: 2580
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListBoundDatatypes();

		// Token: 0x06000A15 RID: 2581
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000A16 RID: 2582
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
