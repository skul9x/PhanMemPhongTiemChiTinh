using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001AA RID: 426
	[TypeLibType(2)]
	[Guid("10022F00-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class ServerRoleClass : _ServerRole, ServerRole
	{
		// Token: 0x06002132 RID: 8498
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ServerRoleClass();

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06002133 RID: 8499
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06002134 RID: 8500
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06002135 RID: 8501
		// (set) Token: 0x06002136 RID: 8502
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06002137 RID: 8503
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06002138 RID: 8504
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06002139 RID: 8505
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x0600213A RID: 8506
		[DispId(10)]
		public virtual extern string FullName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x0600213B RID: 8507
		[DispId(11)]
		public virtual extern string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600213C RID: 8508
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumServerRolePermission();

		// Token: 0x0600213D RID: 8509
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumServerRoleMember();

		// Token: 0x0600213E RID: 8510
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x0600213F RID: 8511
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);
	}
}
