using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000155 RID: 341
	[TypeLibType(4288)]
	[Guid("10031206-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _ReplicationSecurity : _IVSQLDMOStdObject
	{
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001656 RID: 5718
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001657 RID: 5719
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001658 RID: 5720
		// (set) Token: 0x06001659 RID: 5721
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600165A RID: 5722
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x0600165B RID: 5723
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600165C RID: 5724
		// (set) Token: 0x0600165D RID: 5725
		[DispId(10)]
		SQLDMO_REPLSECURITY_TYPE SecurityMode { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600165E RID: 5726
		// (set) Token: 0x0600165F RID: 5727
		[DispId(12)]
		string StandardLogin { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001660 RID: 5728
		// (set) Token: 0x06001661 RID: 5729
		[DispId(13)]
		string StandardPassword { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
