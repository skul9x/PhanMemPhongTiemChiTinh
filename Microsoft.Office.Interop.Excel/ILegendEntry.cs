using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200018F RID: 399
	[Guid("000208BA-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILegendEntry
	{
		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06001BA5 RID: 7077
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06001BA6 RID: 7078
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06001BA7 RID: 7079
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BA8 RID: 7080
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06001BA9 RID: 7081
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06001BAA RID: 7082
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06001BAB RID: 7083
		[DispId(174)]
		LegendKey LegendKey { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BAC RID: 7084
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06001BAD RID: 7085
		// (set) Token: 0x06001BAE RID: 7086
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06001BAF RID: 7087
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06001BB0 RID: 7088
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06001BB1 RID: 7089
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06001BB2 RID: 7090
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06001BB3 RID: 7091
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
