using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F3 RID: 755
	[TypeLibType(4288)]
	[Guid("DF076FDE-8781-4051-A5BC-99F6B7DC04D4")]
	[ComImport]
	public interface LegendKey
	{
		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06002284 RID: 8836
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x06002285 RID: 8837
		[DispId(128)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002286 RID: 8838
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06002287 RID: 8839
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x06002288 RID: 8840
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x06002289 RID: 8841
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x0600228A RID: 8842
		// (set) Token: 0x0600228B RID: 8843
		[DispId(132)]
		bool InvertIfNegative { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600228C RID: 8844
		// (set) Token: 0x0600228D RID: 8845
		[DispId(73)]
		int MarkerBackgroundColor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x0600228E RID: 8846
		// (set) Token: 0x0600228F RID: 8847
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06002290 RID: 8848
		// (set) Token: 0x06002291 RID: 8849
		[DispId(75)]
		int MarkerForegroundColor { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06002292 RID: 8850
		// (set) Token: 0x06002293 RID: 8851
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06002294 RID: 8852
		// (set) Token: 0x06002295 RID: 8853
		[DispId(231)]
		int MarkerSize { [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(231)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F9 RID: 4601
		// (get) Token: 0x06002296 RID: 8854
		// (set) Token: 0x06002297 RID: 8855
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011FA RID: 4602
		// (get) Token: 0x06002298 RID: 8856
		// (set) Token: 0x06002299 RID: 8857
		[DispId(161)]
		int PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011FB RID: 4603
		// (get) Token: 0x0600229A RID: 8858
		// (set) Token: 0x0600229B RID: 8859
		[DispId(162)]
		double PictureUnit { [TypeLibFunc(64)] [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600229C RID: 8860
		[TypeLibFunc(64)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170011FC RID: 4604
		// (get) Token: 0x0600229D RID: 8861
		// (set) Token: 0x0600229E RID: 8862
		[DispId(163)]
		bool Smooth { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011FD RID: 4605
		// (get) Token: 0x0600229F RID: 8863
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011FE RID: 4606
		// (get) Token: 0x060022A0 RID: 8864
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011FF RID: 4607
		// (get) Token: 0x060022A1 RID: 8865
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001200 RID: 4608
		// (get) Token: 0x060022A2 RID: 8866
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001201 RID: 4609
		// (get) Token: 0x060022A3 RID: 8867
		// (set) Token: 0x060022A4 RID: 8868
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x060022A5 RID: 8869
		[DispId(1610743841)]
		ChartFormat Format { [DispId(1610743841)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x060022A6 RID: 8870
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x060022A7 RID: 8871
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x060022A8 RID: 8872
		// (set) Token: 0x060022A9 RID: 8873
		[DispId(2649)]
		double PictureUnit2 { [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2649)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
