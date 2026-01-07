using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001BA RID: 442
	[Guid("10021800-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[DefaultMember("RegisteredServers")]
	[TypeLibType(2)]
	[ComImport]
	public class ServerGroupClass : _ServerGroup, ServerGroup
	{
		// Token: 0x060022C5 RID: 8901
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ServerGroupClass();

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x060022C6 RID: 8902
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060022C7 RID: 8903
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060022C8 RID: 8904
		// (set) Token: 0x060022C9 RID: 8905
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x060022CA RID: 8906
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x060022CB RID: 8907
		[DispId(0)]
		[IndexerName("RegisteredServers")]
		public virtual extern RegisteredServers RegisteredServers { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x060022CC RID: 8908
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060022CD RID: 8909
		// (set) Token: 0x060022CE RID: 8910
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x060022CF RID: 8911
		[DispId(16)]
		public virtual extern ServerGroups ServerGroups { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060022D0 RID: 8912
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();
	}
}
