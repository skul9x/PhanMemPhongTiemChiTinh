using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200011D RID: 285
	[Guid("00020866-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMenu
	{
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x0600096B RID: 2411
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600096C RID: 2412
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x0600096D RID: 2413
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x0600096E RID: 2414
		// (set) Token: 0x0600096F RID: 2415
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000970 RID: 2416
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000971 RID: 2417
		// (set) Token: 0x06000972 RID: 2418
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000973 RID: 2419
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000974 RID: 2420
		[DispId(593)]
		MenuItems MenuItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
