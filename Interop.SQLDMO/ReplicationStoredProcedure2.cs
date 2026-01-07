using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200021A RID: 538
	[Guid("10031616-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReplicationStoredProcedure2 : ReplicationStoredProcedure
	{
		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x060031C5 RID: 12741
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x060031C6 RID: 12742
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x060031C7 RID: 12743
		// (set) Token: 0x060031C8 RID: 12744
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x060031C9 RID: 12745
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x060031CA RID: 12746
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x060031CB RID: 12747
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x060031CC RID: 12748
		[DispId(11)]
		bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x060031CD RID: 12749
		[DispId(12)]
		string Owner { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060031CE RID: 12750
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationArticles();

		// Token: 0x060031CF RID: 12751
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DependencyType);

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x060031D0 RID: 12752
		[DispId(13)]
		bool Encrypted { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
