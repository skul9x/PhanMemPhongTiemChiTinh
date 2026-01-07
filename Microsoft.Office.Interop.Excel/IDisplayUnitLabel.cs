using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001BA RID: 442
	[TypeLibType(4112)]
	[Guid("0002084C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDisplayUnitLabel
	{
		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06001F14 RID: 7956
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06001F15 RID: 7957
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06001F16 RID: 7958
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06001F17 RID: 7959
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001F18 RID: 7960
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06001F19 RID: 7961
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F1A RID: 7962
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06001F1B RID: 7963
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06001F1C RID: 7964
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06001F1D RID: 7965
		// (set) Token: 0x06001F1E RID: 7966
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06001F1F RID: 7967
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06001F20 RID: 7968
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06001F21 RID: 7969
		// (set) Token: 0x06001F22 RID: 7970
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06001F23 RID: 7971
		// (set) Token: 0x06001F24 RID: 7972
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06001F25 RID: 7973
		// (set) Token: 0x06001F26 RID: 7974
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06001F27 RID: 7975
		// (set) Token: 0x06001F28 RID: 7976
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06001F29 RID: 7977
		// (set) Token: 0x06001F2A RID: 7978
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06001F2B RID: 7979
		// (set) Token: 0x06001F2C RID: 7980
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06001F2D RID: 7981
		// (set) Token: 0x06001F2E RID: 7982
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06001F2F RID: 7983
		// (set) Token: 0x06001F30 RID: 7984
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06001F31 RID: 7985
		// (set) Token: 0x06001F32 RID: 7986
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001F33 RID: 7987
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy21();

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06001F34 RID: 7988
		// (set) Token: 0x06001F35 RID: 7989
		[DispId(133)]
		XlChartElementPosition Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06001F36 RID: 7990
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
