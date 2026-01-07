using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000193 RID: 403
	[Guid("000208BE-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITrendline
	{
		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001BE9 RID: 7145
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001BEA RID: 7146
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001BEB RID: 7147
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001BEC RID: 7148
		// (set) Token: 0x06001BED RID: 7149
		[DispId(185)]
		int Backward { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001BEE RID: 7150
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BEF RID: 7151
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001BF0 RID: 7152
		[DispId(158)]
		DataLabel DataLabel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BF1 RID: 7153
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06001BF2 RID: 7154
		// (set) Token: 0x06001BF3 RID: 7155
		[DispId(190)]
		bool DisplayEquation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001BF4 RID: 7156
		// (set) Token: 0x06001BF5 RID: 7157
		[DispId(189)]
		bool DisplayRSquared { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001BF6 RID: 7158
		// (set) Token: 0x06001BF7 RID: 7159
		[DispId(191)]
		int Forward { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06001BF8 RID: 7160
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06001BF9 RID: 7161
		// (set) Token: 0x06001BFA RID: 7162
		[DispId(186)]
		double Intercept { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06001BFB RID: 7163
		// (set) Token: 0x06001BFC RID: 7164
		[DispId(187)]
		bool InterceptIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001BFD RID: 7165
		// (set) Token: 0x06001BFE RID: 7166
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001BFF RID: 7167
		// (set) Token: 0x06001C00 RID: 7168
		[DispId(188)]
		bool NameIsAuto { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001C01 RID: 7169
		// (set) Token: 0x06001C02 RID: 7170
		[DispId(192)]
		int Order { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001C03 RID: 7171
		// (set) Token: 0x06001C04 RID: 7172
		[DispId(184)]
		int Period { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001C05 RID: 7173
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06001C06 RID: 7174
		// (set) Token: 0x06001C07 RID: 7175
		[DispId(108)]
		XlTrendlineType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06001C08 RID: 7176
		// (set) Token: 0x06001C09 RID: 7177
		[DispId(2650)]
		double Backward2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06001C0A RID: 7178
		// (set) Token: 0x06001C0B RID: 7179
		[DispId(2651)]
		double Forward2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06001C0C RID: 7180
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
