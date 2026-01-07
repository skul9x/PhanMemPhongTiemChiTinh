using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200011B RID: 283
	[Guid("00020864-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMenuBar
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000958 RID: 2392
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000959 RID: 2393
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x0600095A RID: 2394
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600095B RID: 2395
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600095C RID: 2396
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600095D RID: 2397
		// (set) Token: 0x0600095E RID: 2398
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600095F RID: 2399
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000960 RID: 2400
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000961 RID: 2401
		[DispId(591)]
		Menus Menus { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000962 RID: 2402
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();
	}
}
