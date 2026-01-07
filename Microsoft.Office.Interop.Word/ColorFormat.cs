using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000171 RID: 369
	[DefaultMember("RGB")]
	[Guid("000209C6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ColorFormat
	{
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x0600141E RID: 5150
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x0600141F RID: 5151
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001420 RID: 5152
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001421 RID: 5153
		// (set) Token: 0x06001422 RID: 5154
		[DispId(0)]
		[IndexerName("RGB")]
		int RGB { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001423 RID: 5155
		// (set) Token: 0x06001424 RID: 5156
		[DispId(100)]
		int SchemeColor { [DispId(100)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001425 RID: 5157
		[DispId(101)]
		MsoColorType Type { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001426 RID: 5158
		// (set) Token: 0x06001427 RID: 5159
		[DispId(102)]
		string Name { [TypeLibFunc(64)] [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(102)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001428 RID: 5160
		// (set) Token: 0x06001429 RID: 5161
		[DispId(103)]
		float TintAndShade { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x0600142A RID: 5162
		// (set) Token: 0x0600142B RID: 5163
		[DispId(104)]
		MsoTriState OverPrint { [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x0600142C RID: 5164
		// (set) Token: 0x0600142D RID: 5165
		[DispId(105)]
		float Ink { [TypeLibFunc(64)] [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x0600142E RID: 5166
		// (set) Token: 0x0600142F RID: 5167
		[DispId(106)]
		int Cyan { [DispId(106)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001430 RID: 5168
		// (set) Token: 0x06001431 RID: 5169
		[DispId(107)]
		int Magenta { [DispId(107)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001432 RID: 5170
		// (set) Token: 0x06001433 RID: 5171
		[DispId(108)]
		int Yellow { [DispId(108)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001434 RID: 5172
		// (set) Token: 0x06001435 RID: 5173
		[DispId(109)]
		int Black { [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001436 RID: 5174
		[DispId(110)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCMYK([In] int Cyan, [In] int Magenta, [In] int Yellow, [In] int Black);

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001437 RID: 5175
		// (set) Token: 0x06001438 RID: 5176
		[DispId(200)]
		WdThemeColorIndex ObjectThemeColor { [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001439 RID: 5177
		// (set) Token: 0x0600143A RID: 5178
		[DispId(201)]
		float Brightness { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
