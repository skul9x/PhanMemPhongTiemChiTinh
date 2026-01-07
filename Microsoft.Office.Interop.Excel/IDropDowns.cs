using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000141 RID: 321
	[Guid("0002088C-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDropDowns : IEnumerable
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000FC5 RID: 4037
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000FC6 RID: 4038
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000FC7 RID: 4039
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000FC8 RID: 4040
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x06000FC9 RID: 4041
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06000FCA RID: 4042
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06000FCB RID: 4043
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06000FCC RID: 4044
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06000FCD RID: 4045
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000FCE RID: 4046
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000FCF RID: 4047
		// (set) Token: 0x06000FD0 RID: 4048
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000FD1 RID: 4049
		// (set) Token: 0x06000FD2 RID: 4050
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FD3 RID: 4051
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000FD4 RID: 4052
		// (set) Token: 0x06000FD5 RID: 4053
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000FD6 RID: 4054
		// (set) Token: 0x06000FD7 RID: 4055
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FD8 RID: 4056
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000FD9 RID: 4057
		// (set) Token: 0x06000FDA RID: 4058
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000FDB RID: 4059
		// (set) Token: 0x06000FDC RID: 4060
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000FDD RID: 4061
		// (set) Token: 0x06000FDE RID: 4062
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FDF RID: 4063
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06000FE0 RID: 4064
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000FE1 RID: 4065
		// (set) Token: 0x06000FE2 RID: 4066
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FE3 RID: 4067
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000FE4 RID: 4068
		// (set) Token: 0x06000FE5 RID: 4069
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000FE6 RID: 4070
		// (set) Token: 0x06000FE7 RID: 4071
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000FE8 RID: 4072
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000FE9 RID: 4073
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000FEA RID: 4074
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddItem([MarshalAs(UnmanagedType.Struct)] [In] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000FEB RID: 4075
		// (set) Token: 0x06000FEC RID: 4076
		[DispId(1122)]
		bool Display3DShading { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000FED RID: 4077
		// (set) Token: 0x06000FEE RID: 4078
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000FEF RID: 4079
		// (set) Token: 0x06000FF0 RID: 4080
		[DispId(1058)]
		string LinkedCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000FF1 RID: 4081
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy31();

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000FF2 RID: 4082
		// (set) Token: 0x06000FF3 RID: 4083
		[DispId(861)]
		object List { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06000FF4 RID: 4084
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy33();

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000FF5 RID: 4085
		// (set) Token: 0x06000FF6 RID: 4086
		[DispId(847)]
		string ListFillRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000FF7 RID: 4087
		// (set) Token: 0x06000FF8 RID: 4088
		[DispId(850)]
		int ListIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000FF9 RID: 4089
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x06000FFA RID: 4090
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveAllItems();

		// Token: 0x06000FFB RID: 4091
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000FFC RID: 4092
		// (set) Token: 0x06000FFD RID: 4093
		[DispId(1123)]
		object Selected { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000FFE RID: 4094
		// (set) Token: 0x06000FFF RID: 4095
		[DispId(6)]
		int Value { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001000 RID: 4096
		// (set) Token: 0x06001001 RID: 4097
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001002 RID: 4098
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001003 RID: 4099
		// (set) Token: 0x06001004 RID: 4100
		[DispId(848)]
		int DropDownLines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001005 RID: 4101
		// (set) Token: 0x06001006 RID: 4102
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001007 RID: 4103
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DropDown Add([In] double Left, [In] double Top, [In] double Width, [In] double Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Editable);

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001008 RID: 4104
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001009 RID: 4105
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x0600100A RID: 4106
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600100B RID: 4107
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
