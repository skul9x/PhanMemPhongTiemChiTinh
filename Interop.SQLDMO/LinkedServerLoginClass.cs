using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B2 RID: 434
	[ClassInterface(0)]
	[Guid("10023400-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class LinkedServerLoginClass : _LinkedServerLogin, LinkedServerLogin
	{
		// Token: 0x060021C9 RID: 8649
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern LinkedServerLoginClass();

		// Token: 0x170010DD RID: 4317
		// (get) Token: 0x060021CA RID: 8650
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x060021CB RID: 8651
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x060021CC RID: 8652
		// (set) Token: 0x060021CD RID: 8653
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x060021CE RID: 8654
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x060021CF RID: 8655
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x060021D0 RID: 8656
		// (set) Token: 0x060021D1 RID: 8657
		[DispId(11)]
		public virtual extern string LocalLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x060021D2 RID: 8658
		// (set) Token: 0x060021D3 RID: 8659
		[DispId(12)]
		public virtual extern string RemoteUser { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E4 RID: 4324
		// (set) Token: 0x060021D4 RID: 8660
		[DispId(13)]
		public virtual extern string RemotePassword { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x060021D5 RID: 8661
		// (set) Token: 0x060021D6 RID: 8662
		[DispId(14)]
		public virtual extern bool Impersonate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021D7 RID: 8663
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();
	}
}
