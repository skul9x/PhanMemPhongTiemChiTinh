using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000153 RID: 339
	[ClassInterface(0)]
	[TypeLibType(2)]
	[Guid("10031200-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class ReplicationSecurityClass : _ReplicationSecurity, ReplicationSecurity
	{
		// Token: 0x06001649 RID: 5705
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ReplicationSecurityClass();

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x0600164A RID: 5706
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600164B RID: 5707
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600164C RID: 5708
		// (set) Token: 0x0600164D RID: 5709
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x0600164E RID: 5710
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x0600164F RID: 5711
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001650 RID: 5712
		// (set) Token: 0x06001651 RID: 5713
		[DispId(10)]
		public virtual extern SQLDMO_REPLSECURITY_TYPE SecurityMode { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001652 RID: 5714
		// (set) Token: 0x06001653 RID: 5715
		[DispId(12)]
		public virtual extern string StandardLogin { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001654 RID: 5716
		// (set) Token: 0x06001655 RID: 5717
		[DispId(13)]
		public virtual extern string StandardPassword { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
