using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000185 RID: 389
	[Guid("0002084A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAxisTitle
	{
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06001A31 RID: 6705
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06001A32 RID: 6706
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06001A33 RID: 6707
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06001A34 RID: 6708
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A35 RID: 6709
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06001A36 RID: 6710
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A37 RID: 6711
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06001A38 RID: 6712
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06001A39 RID: 6713
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06001A3A RID: 6714
		// (set) Token: 0x06001A3B RID: 6715
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06001A3C RID: 6716
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06001A3D RID: 6717
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06001A3E RID: 6718
		// (set) Token: 0x06001A3F RID: 6719
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06001A40 RID: 6720
		// (set) Token: 0x06001A41 RID: 6721
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06001A42 RID: 6722
		// (set) Token: 0x06001A43 RID: 6723
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06001A44 RID: 6724
		// (set) Token: 0x06001A45 RID: 6725
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06001A46 RID: 6726
		// (set) Token: 0x06001A47 RID: 6727
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06001A48 RID: 6728
		// (set) Token: 0x06001A49 RID: 6729
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06001A4A RID: 6730
		// (set) Token: 0x06001A4B RID: 6731
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06001A4C RID: 6732
		// (set) Token: 0x06001A4D RID: 6733
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06001A4E RID: 6734
		// (set) Token: 0x06001A4F RID: 6735
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06001A50 RID: 6736
		// (set) Token: 0x06001A51 RID: 6737
		[DispId(2648)]
		bool IncludeInLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06001A52 RID: 6738
		// (set) Token: 0x06001A53 RID: 6739
		[DispId(133)]
		XlChartElementPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06001A54 RID: 6740
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
