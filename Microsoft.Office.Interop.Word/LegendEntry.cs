using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F2 RID: 754
	[TypeLibType(4288)]
	[Guid("C4A02049-024C-4273-8934-E48CC21479A9")]
	[ComImport]
	public interface LegendEntry
	{
		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x06002275 RID: 8821
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002276 RID: 8822
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x06002277 RID: 8823
		[DispId(146)]
		ChartFont Font { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x06002278 RID: 8824
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E6 RID: 4582
		// (get) Token: 0x06002279 RID: 8825
		[DispId(174)]
		LegendKey LegendKey { [DispId(174)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600227A RID: 8826
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170011E7 RID: 4583
		// (get) Token: 0x0600227B RID: 8827
		// (set) Token: 0x0600227C RID: 8828
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170011E8 RID: 4584
		// (get) Token: 0x0600227D RID: 8829
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E9 RID: 4585
		// (get) Token: 0x0600227E RID: 8830
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x0600227F RID: 8831
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06002280 RID: 8832
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06002281 RID: 8833
		[DispId(1610743820)]
		ChartFormat Format { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06002282 RID: 8834
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011EE RID: 4590
		// (get) Token: 0x06002283 RID: 8835
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
