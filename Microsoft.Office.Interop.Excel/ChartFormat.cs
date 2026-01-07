using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000332 RID: 818
	[InterfaceType(2)]
	[Guid("000244B2-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ChartFormat
	{
		// Token: 0x1700215E RID: 8542
		// (get) Token: 0x06004130 RID: 16688
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700215F RID: 8543
		// (get) Token: 0x06004131 RID: 16689
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002160 RID: 8544
		// (get) Token: 0x06004132 RID: 16690
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002161 RID: 8545
		// (get) Token: 0x06004133 RID: 16691
		[DispId(1663)]
		FillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002162 RID: 8546
		// (get) Token: 0x06004134 RID: 16692
		[DispId(2663)]
		GlowFormat Glow { [DispId(2663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002163 RID: 8547
		// (get) Token: 0x06004135 RID: 16693
		[DispId(817)]
		LineFormat Line { [DispId(817)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002164 RID: 8548
		// (get) Token: 0x06004136 RID: 16694
		[DispId(1631)]
		PictureFormat PictureFormat { [DispId(1631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002165 RID: 8549
		// (get) Token: 0x06004137 RID: 16695
		[DispId(103)]
		ShadowFormat Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002166 RID: 8550
		// (get) Token: 0x06004138 RID: 16696
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [DispId(2662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002167 RID: 8551
		// (get) Token: 0x06004139 RID: 16697
		[DispId(2659)]
		TextFrame2 TextFrame2 { [DispId(2659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002168 RID: 8552
		// (get) Token: 0x0600413A RID: 16698
		[DispId(1703)]
		ThreeDFormat ThreeD { [DispId(1703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
