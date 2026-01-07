using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000176 RID: 374
	[TypeLibType(4288)]
	[Guid("10031606-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface ReplicationStoredProcedure : _IVSQLDMOStdObject
	{
		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06001997 RID: 6551
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06001998 RID: 6552
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06001999 RID: 6553
		// (set) Token: 0x0600199A RID: 6554
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x0600199B RID: 6555
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x0600199C RID: 6556
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x0600199D RID: 6557
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x0600199E RID: 6558
		[DispId(11)]
		bool SystemObject { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x0600199F RID: 6559
		[DispId(12)]
		string Owner { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060019A0 RID: 6560
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationArticles();

		// Token: 0x060019A1 RID: 6561
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DependencyType);
	}
}
