using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021A RID: 538
	[TypeLibType(4112)]
	[Guid("000244B0-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRectangularGradient
	{
		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x0600238A RID: 9098
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x0600238B RID: 9099
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x0600238C RID: 9100
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x0600238D RID: 9101
		[DispId(2761)]
		ColorStops ColorStops { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x0600238E RID: 9102
		// (set) Token: 0x0600238F RID: 9103
		[DispId(2762)]
		double RectangleTop { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06002390 RID: 9104
		// (set) Token: 0x06002391 RID: 9105
		[DispId(2763)]
		double RectangleBottom { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06002392 RID: 9106
		// (set) Token: 0x06002393 RID: 9107
		[DispId(2764)]
		double RectangleLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06002394 RID: 9108
		// (set) Token: 0x06002395 RID: 9109
		[DispId(2765)]
		double RectangleRight { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
