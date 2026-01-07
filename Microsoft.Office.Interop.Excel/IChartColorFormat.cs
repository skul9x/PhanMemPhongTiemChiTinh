using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000182 RID: 386
	[DefaultMember("_Default")]
	[Guid("00024436-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartColorFormat
	{
		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060019B2 RID: 6578
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060019B3 RID: 6579
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060019B4 RID: 6580
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060019B5 RID: 6581
		// (set) Token: 0x060019B6 RID: 6582
		[DispId(1646)]
		int SchemeColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060019B7 RID: 6583
		[DispId(1055)]
		int RGB { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060019B8 RID: 6584
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060019B9 RID: 6585
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
