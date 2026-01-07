using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000184 RID: 388
	[Guid("00020849-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartTitle
	{
		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06001A0D RID: 6669
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001A0E RID: 6670
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001A0F RID: 6671
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001A10 RID: 6672
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001A11 RID: 6673
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001A12 RID: 6674
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A13 RID: 6675
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001A14 RID: 6676
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001A15 RID: 6677
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06001A16 RID: 6678
		// (set) Token: 0x06001A17 RID: 6679
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06001A18 RID: 6680
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06001A19 RID: 6681
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06001A1A RID: 6682
		// (set) Token: 0x06001A1B RID: 6683
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001A1C RID: 6684
		// (set) Token: 0x06001A1D RID: 6685
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001A1E RID: 6686
		// (set) Token: 0x06001A1F RID: 6687
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001A20 RID: 6688
		// (set) Token: 0x06001A21 RID: 6689
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06001A22 RID: 6690
		// (set) Token: 0x06001A23 RID: 6691
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06001A24 RID: 6692
		// (set) Token: 0x06001A25 RID: 6693
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06001A26 RID: 6694
		// (set) Token: 0x06001A27 RID: 6695
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06001A28 RID: 6696
		// (set) Token: 0x06001A29 RID: 6697
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06001A2A RID: 6698
		// (set) Token: 0x06001A2B RID: 6699
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06001A2C RID: 6700
		// (set) Token: 0x06001A2D RID: 6701
		[DispId(2648)]
		bool IncludeInLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06001A2E RID: 6702
		// (set) Token: 0x06001A2F RID: 6703
		[DispId(133)]
		XlChartElementPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06001A30 RID: 6704
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
