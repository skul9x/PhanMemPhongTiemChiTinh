using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021C RID: 540
	[Guid("000244B2-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartFormat
	{
		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x0600239F RID: 9119
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x060023A0 RID: 9120
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x060023A1 RID: 9121
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x060023A2 RID: 9122
		[DispId(1663)]
		FillFormat Fill { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x060023A3 RID: 9123
		[DispId(2663)]
		GlowFormat Glow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x060023A4 RID: 9124
		[DispId(817)]
		LineFormat Line { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x060023A5 RID: 9125
		[DispId(1631)]
		PictureFormat PictureFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060023A6 RID: 9126
		[DispId(103)]
		ShadowFormat Shadow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x060023A7 RID: 9127
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060023A8 RID: 9128
		[DispId(2659)]
		TextFrame2 TextFrame2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060023A9 RID: 9129
		[DispId(1703)]
		ThreeDFormat ThreeD { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
