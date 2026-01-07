using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000168 RID: 360
	[Guid("000208CF-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IChartObject
	{
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06001793 RID: 6035
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06001794 RID: 6036
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06001795 RID: 6037
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06001796 RID: 6038
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001797 RID: 6039
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06001798 RID: 6040
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Copy();

		// Token: 0x06001799 RID: 6041
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x0600179A RID: 6042
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x0600179B RID: 6043
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x0600179C RID: 6044
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x0600179D RID: 6045
		// (set) Token: 0x0600179E RID: 6046
		[DispId(600)]
		bool Enabled { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x0600179F RID: 6047
		// (set) Token: 0x060017A0 RID: 6048
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x060017A1 RID: 6049
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x060017A2 RID: 6050
		// (set) Token: 0x060017A3 RID: 6051
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x060017A4 RID: 6052
		// (set) Token: 0x060017A5 RID: 6053
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x060017A6 RID: 6054
		// (set) Token: 0x060017A7 RID: 6055
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x060017A8 RID: 6056
		// (set) Token: 0x060017A9 RID: 6057
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x060017AA RID: 6058
		// (set) Token: 0x060017AB RID: 6059
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060017AC RID: 6060
		// (set) Token: 0x060017AD RID: 6061
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060017AE RID: 6062
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060017AF RID: 6063
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060017B0 RID: 6064
		// (set) Token: 0x060017B1 RID: 6065
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060017B2 RID: 6066
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060017B3 RID: 6067
		// (set) Token: 0x060017B4 RID: 6068
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060017B5 RID: 6069
		// (set) Token: 0x060017B6 RID: 6070
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060017B7 RID: 6071
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060017B8 RID: 6072
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060017B9 RID: 6073
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060017BA RID: 6074
		[DispId(7)]
		Chart Chart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060017BB RID: 6075
		// (set) Token: 0x060017BC RID: 6076
		[DispId(1529)]
		bool ProtectChartObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x060017BD RID: 6077
		// (set) Token: 0x060017BE RID: 6078
		[DispId(619)]
		bool RoundedCorners { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x060017BF RID: 6079
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x060017C0 RID: 6080
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x060017C1 RID: 6081
		// (set) Token: 0x060017C2 RID: 6082
		[DispId(103)]
		bool Shadow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060017C3 RID: 6083
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();
	}
}
