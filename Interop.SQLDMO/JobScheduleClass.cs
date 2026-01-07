using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200012B RID: 299
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("10041600-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class JobScheduleClass : _JobSchedule, JobSchedule
	{
		// Token: 0x060013B6 RID: 5046
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern JobScheduleClass();

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x060013B7 RID: 5047
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060013B8 RID: 5048
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x060013B9 RID: 5049
		// (set) Token: 0x060013BA RID: 5050
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x060013BB RID: 5051
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x060013BC RID: 5052
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x060013BD RID: 5053
		// (set) Token: 0x060013BE RID: 5054
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x060013BF RID: 5055
		// (set) Token: 0x060013C0 RID: 5056
		[DispId(11)]
		public virtual extern bool Enabled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060013C1 RID: 5057
		[DispId(12)]
		public virtual extern Schedule Schedule { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060013C2 RID: 5058
		[DispId(13)]
		public virtual extern string DateCreated { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060013C3 RID: 5059
		[DispId(14)]
		public virtual extern int ScheduleID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060013C4 RID: 5060
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060013C5 RID: 5061
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060013C6 RID: 5062
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060013C7 RID: 5063
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060013C8 RID: 5064
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();
	}
}
