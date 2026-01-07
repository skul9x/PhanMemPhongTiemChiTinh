using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000164 RID: 356
	[TypeLibType(4288)]
	[Guid("10033116-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _DistributionArticle2 : _DistributionArticle
	{
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x060017D2 RID: 6098
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x060017D3 RID: 6099
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x060017D4 RID: 6100
		// (set) Token: 0x060017D5 RID: 6101
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x060017D6 RID: 6102
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x060017D7 RID: 6103
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x060017D8 RID: 6104
		// (set) Token: 0x060017D9 RID: 6105
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060017DA RID: 6106
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060017DB RID: 6107
		// (set) Token: 0x060017DC RID: 6108
		[DispId(11)]
		string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060017DD RID: 6109
		// (set) Token: 0x060017DE RID: 6110
		[DispId(12)]
		string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060017DF RID: 6111
		// (set) Token: 0x060017E0 RID: 6112
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060017E1 RID: 6113
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060017E2 RID: 6114
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060017E3 RID: 6115
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060017E4 RID: 6116
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x17000BD8 RID: 3032
		// (set) Token: 0x060017E5 RID: 6117
		[DispId(14)]
		int ID_2 { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
