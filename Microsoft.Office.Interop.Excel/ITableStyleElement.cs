using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200020F RID: 527
	[Guid("000244A5-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITableStyleElement
	{
		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06002318 RID: 8984
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06002319 RID: 8985
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x0600231A RID: 8986
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x0600231B RID: 8987
		[DispId(2735)]
		bool HasFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x0600231C RID: 8988
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x0600231D RID: 8989
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x0600231E RID: 8990
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x0600231F RID: 8991
		// (set) Token: 0x06002320 RID: 8992
		[DispId(2736)]
		int StripeSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002321 RID: 8993
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
