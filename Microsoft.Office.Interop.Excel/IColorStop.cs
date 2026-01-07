using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000217 RID: 535
	[Guid("000244AD-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IColorStop
	{
		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x0600236F RID: 9071
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x06002370 RID: 9072
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x06002371 RID: 9073
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002372 RID: 9074
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06002373 RID: 9075
		// (set) Token: 0x06002374 RID: 9076
		[DispId(99)]
		object Color { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06002375 RID: 9077
		// (set) Token: 0x06002376 RID: 9078
		[DispId(2365)]
		int ThemeColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06002377 RID: 9079
		// (set) Token: 0x06002378 RID: 9080
		[DispId(2366)]
		object TintAndShade { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06002379 RID: 9081
		// (set) Token: 0x0600237A RID: 9082
		[DispId(133)]
		double Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
