using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200012D RID: 301
	[TypeLibType(4288)]
	[Guid("10041606-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _JobSchedule : _IVSQLDMOStdObject
	{
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060013C9 RID: 5065
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060013CA RID: 5066
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060013CB RID: 5067
		// (set) Token: 0x060013CC RID: 5068
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060013CD RID: 5069
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x060013CE RID: 5070
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x060013CF RID: 5071
		// (set) Token: 0x060013D0 RID: 5072
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x060013D1 RID: 5073
		// (set) Token: 0x060013D2 RID: 5074
		[DispId(11)]
		bool Enabled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x060013D3 RID: 5075
		[DispId(12)]
		Schedule Schedule { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x060013D4 RID: 5076
		[DispId(13)]
		string DateCreated { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x060013D5 RID: 5077
		[DispId(14)]
		int ScheduleID { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060013D6 RID: 5078
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x060013D7 RID: 5079
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060013D8 RID: 5080
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060013D9 RID: 5081
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x060013DA RID: 5082
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();
	}
}
