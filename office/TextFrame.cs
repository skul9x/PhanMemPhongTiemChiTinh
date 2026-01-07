using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006A RID: 106
	[Guid("000C0320-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface TextFrame : _IMsoDispObj
	{
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060003D9 RID: 985
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060003DA RID: 986
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060003DB RID: 987
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060003DC RID: 988
		// (set) Token: 0x060003DD RID: 989
		[DispId(100)]
		float MarginBottom { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060003DE RID: 990
		// (set) Token: 0x060003DF RID: 991
		[DispId(101)]
		float MarginLeft { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060003E0 RID: 992
		// (set) Token: 0x060003E1 RID: 993
		[DispId(102)]
		float MarginRight { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060003E2 RID: 994
		// (set) Token: 0x060003E3 RID: 995
		[DispId(103)]
		float MarginTop { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060003E4 RID: 996
		// (set) Token: 0x060003E5 RID: 997
		[DispId(104)]
		MsoTextOrientation Orientation { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
