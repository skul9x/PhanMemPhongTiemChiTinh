using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000174 RID: 372
	[Guid("10031406-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReplicationTable : _IVSQLDMOStdObject
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06001981 RID: 6529
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06001982 RID: 6530
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06001983 RID: 6531
		// (set) Token: 0x06001984 RID: 6532
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06001985 RID: 6533
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06001986 RID: 6534
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06001987 RID: 6535
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06001988 RID: 6536
		[DispId(10)]
		string Owner { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06001989 RID: 6537
		[DispId(11)]
		bool HasPrimaryKey { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x0600198A RID: 6538
		[DispId(12)]
		Columns Columns { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x0600198B RID: 6539
		[DispId(13)]
		bool HasGuidColumn { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x0600198C RID: 6540
		[DispId(14)]
		bool HasTimeStampColumn { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600198D RID: 6541
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationArticles();
	}
}
