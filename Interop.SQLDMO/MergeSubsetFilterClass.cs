using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200018F RID: 399
	[ClassInterface(0)]
	[Guid("10035100-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class MergeSubsetFilterClass : _MergeSubsetFilter, MergeSubsetFilter
	{
		// Token: 0x06001DA2 RID: 7586
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern MergeSubsetFilterClass();

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06001DA3 RID: 7587
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06001DA4 RID: 7588
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06001DA5 RID: 7589
		// (set) Token: 0x06001DA6 RID: 7590
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06001DA7 RID: 7591
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06001DA8 RID: 7592
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06001DA9 RID: 7593
		// (set) Token: 0x06001DAA RID: 7594
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06001DAB RID: 7595
		// (set) Token: 0x06001DAC RID: 7596
		[DispId(10)]
		public virtual extern string JoinArticleName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06001DAD RID: 7597
		// (set) Token: 0x06001DAE RID: 7598
		[DispId(11)]
		public virtual extern string JoinFilterClause { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06001DAF RID: 7599
		[DispId(12)]
		public virtual extern int ID { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06001DB0 RID: 7600
		// (set) Token: 0x06001DB1 RID: 7601
		[DispId(13)]
		public virtual extern bool JoinUniqueKey { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001DB2 RID: 7602
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06001DB3 RID: 7603
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x06001DB4 RID: 7604
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x06001DB5 RID: 7605
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();
	}
}
