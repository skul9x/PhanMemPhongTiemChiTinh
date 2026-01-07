using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D2 RID: 210
	[Guid("10021A06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SystemDatatype : _IVSQLDMOStdObject
	{
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000B7F RID: 2943
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000B80 RID: 2944
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000B81 RID: 2945
		// (set) Token: 0x06000B82 RID: 2946
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000B83 RID: 2947
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000B84 RID: 2948
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000B85 RID: 2949
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000B86 RID: 2950
		[DispId(11)]
		int MaximumLength { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000B87 RID: 2951
		[DispId(12)]
		bool AllowNulls { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000B88 RID: 2952
		[DispId(13)]
		bool IsNumeric { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000B89 RID: 2953
		[DispId(14)]
		bool AllowIdentity { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000B8A RID: 2954
		[DispId(15)]
		bool IsVariableLength { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000B8B RID: 2955
		[DispId(16)]
		bool AllowLength { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000B8C RID: 2956
		[DispId(17)]
		int MaximumChar { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
