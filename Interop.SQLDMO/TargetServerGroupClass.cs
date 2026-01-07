using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000134 RID: 308
	[Guid("10041100-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[TypeLibType(2)]
	[ComImport]
	public class TargetServerGroupClass : _TargetServerGroup, TargetServerGroup
	{
		// Token: 0x06001435 RID: 5173
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TargetServerGroupClass();

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001436 RID: 5174
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06001437 RID: 5175
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001438 RID: 5176
		// (set) Token: 0x06001439 RID: 5177
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600143A RID: 5178
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600143B RID: 5179
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600143C RID: 5180
		// (set) Token: 0x0600143D RID: 5181
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600143E RID: 5182
		[DispId(10)]
		public virtual extern int GroupID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600143F RID: 5183
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001440 RID: 5184
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001441 RID: 5185
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001442 RID: 5186
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001443 RID: 5187
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06001444 RID: 5188
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListMemberServers();

		// Token: 0x06001445 RID: 5189
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddMemberServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001446 RID: 5190
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveMemberServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);
	}
}
