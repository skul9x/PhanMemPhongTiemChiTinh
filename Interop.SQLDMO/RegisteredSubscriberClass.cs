using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000150 RID: 336
	[TypeLibType(2)]
	[Guid("10030900-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class RegisteredSubscriberClass : _RegisteredSubscriber, RegisteredSubscriber
	{
		// Token: 0x0600161E RID: 5662
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RegisteredSubscriberClass();

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600161F RID: 5663
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06001620 RID: 5664
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06001621 RID: 5665
		// (set) Token: 0x06001622 RID: 5666
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001623 RID: 5667
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001624 RID: 5668
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001625 RID: 5669
		// (set) Token: 0x06001626 RID: 5670
		[DispId(10)]
		public virtual extern string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001627 RID: 5671
		// (set) Token: 0x06001628 RID: 5672
		[DispId(11)]
		public virtual extern SQLDMO_SUBSCRIBER_TYPE Type { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001629 RID: 5673
		// (set) Token: 0x0600162A RID: 5674
		[DispId(12)]
		public virtual extern string Description { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600162B RID: 5675
		[DispId(15)]
		public virtual extern ReplicationSecurity ReplicationSecurity { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600162C RID: 5676
		[DispId(16)]
		public virtual extern Schedule DefaultDistributionSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x0600162D RID: 5677
		[DispId(17)]
		public virtual extern Schedule DefaultMergeSchedule { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600162E RID: 5678
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x0600162F RID: 5679
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x06001630 RID: 5680
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001631 RID: 5681
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001632 RID: 5682
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x06001633 RID: 5683
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);
	}
}
