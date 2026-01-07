using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B4 RID: 436
	[TypeLibType(4288)]
	[Guid("10023406-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _LinkedServerLogin : _IVSQLDMOStdObject
	{
		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x060021D8 RID: 8664
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x060021D9 RID: 8665
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x060021DA RID: 8666
		// (set) Token: 0x060021DB RID: 8667
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x060021DC RID: 8668
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x060021DD RID: 8669
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060021DE RID: 8670
		// (set) Token: 0x060021DF RID: 8671
		[DispId(11)]
		string LocalLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x060021E0 RID: 8672
		// (set) Token: 0x060021E1 RID: 8673
		[DispId(12)]
		string RemoteUser { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010ED RID: 4333
		// (set) Token: 0x060021E2 RID: 8674
		[DispId(13)]
		string RemotePassword { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x060021E3 RID: 8675
		// (set) Token: 0x060021E4 RID: 8676
		[DispId(14)]
		bool Impersonate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021E5 RID: 8677
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
