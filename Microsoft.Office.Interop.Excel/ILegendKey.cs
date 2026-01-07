using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000191 RID: 401
	[Guid("000208BC-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILegendKey
	{
		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06001BBB RID: 7099
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06001BBC RID: 7100
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06001BBD RID: 7101
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06001BBE RID: 7102
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BBF RID: 7103
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x06001BC0 RID: 7104
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06001BC1 RID: 7105
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001BC2 RID: 7106
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001BC3 RID: 7107
		// (set) Token: 0x06001BC4 RID: 7108
		[DispId(132)]
		bool InvertIfNegative { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001BC5 RID: 7109
		// (set) Token: 0x06001BC6 RID: 7110
		[DispId(73)]
		int MarkerBackgroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001BC7 RID: 7111
		// (set) Token: 0x06001BC8 RID: 7112
		[DispId(74)]
		XlColorIndex MarkerBackgroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001BC9 RID: 7113
		// (set) Token: 0x06001BCA RID: 7114
		[DispId(75)]
		int MarkerForegroundColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001BCB RID: 7115
		// (set) Token: 0x06001BCC RID: 7116
		[DispId(76)]
		XlColorIndex MarkerForegroundColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001BCD RID: 7117
		// (set) Token: 0x06001BCE RID: 7118
		[DispId(231)]
		int MarkerSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001BCF RID: 7119
		// (set) Token: 0x06001BD0 RID: 7120
		[DispId(72)]
		XlMarkerStyle MarkerStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001BD1 RID: 7121
		// (set) Token: 0x06001BD2 RID: 7122
		[DispId(161)]
		int PictureType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001BD3 RID: 7123
		// (set) Token: 0x06001BD4 RID: 7124
		[DispId(162)]
		int PictureUnit { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001BD5 RID: 7125
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06001BD6 RID: 7126
		// (set) Token: 0x06001BD7 RID: 7127
		[DispId(163)]
		bool Smooth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06001BD8 RID: 7128
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06001BD9 RID: 7129
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06001BDA RID: 7130
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06001BDB RID: 7131
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06001BDC RID: 7132
		// (set) Token: 0x06001BDD RID: 7133
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001BDE RID: 7134
		// (set) Token: 0x06001BDF RID: 7135
		[DispId(2649)]
		double PictureUnit2 { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001BE0 RID: 7136
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
