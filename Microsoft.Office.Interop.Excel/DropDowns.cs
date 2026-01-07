using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200025D RID: 605
	[TypeLibType(4112)]
	[Guid("0002088C-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface DropDowns
	{
		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x06002DE8 RID: 11752
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06002DE9 RID: 11753
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06002DEA RID: 11754
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002DEB RID: 11755
		[DispId(65539)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x06002DEC RID: 11756
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06002DED RID: 11757
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06002DEE RID: 11758
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06002DEF RID: 11759
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06002DF0 RID: 11760
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002DF1 RID: 11761
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06002DF2 RID: 11762
		// (set) Token: 0x06002DF3 RID: 11763
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016CF RID: 5839
		// (get) Token: 0x06002DF4 RID: 11764
		// (set) Token: 0x06002DF5 RID: 11765
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002DF6 RID: 11766
		[DispId(65548)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x170016D0 RID: 5840
		// (get) Token: 0x06002DF7 RID: 11767
		// (set) Token: 0x06002DF8 RID: 11768
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D1 RID: 5841
		// (get) Token: 0x06002DF9 RID: 11769
		// (set) Token: 0x06002DFA RID: 11770
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002DFB RID: 11771
		[TypeLibFunc(1089)]
		[DispId(65551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06002DFC RID: 11772
		// (set) Token: 0x06002DFD RID: 11773
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x06002DFE RID: 11774
		// (set) Token: 0x06002DFF RID: 11775
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06002E00 RID: 11776
		// (set) Token: 0x06002E01 RID: 11777
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002E02 RID: 11778
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06002E03 RID: 11779
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06002E04 RID: 11780
		// (set) Token: 0x06002E05 RID: 11781
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002E06 RID: 11782
		[DispId(65558)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x06002E07 RID: 11783
		// (set) Token: 0x06002E08 RID: 11784
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x06002E09 RID: 11785
		// (set) Token: 0x06002E0A RID: 11786
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x06002E0B RID: 11787
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170016D9 RID: 5849
		// (get) Token: 0x06002E0C RID: 11788
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002E0D RID: 11789
		[DispId(851)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddItem([MarshalAs(UnmanagedType.Struct)] [In] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170016DA RID: 5850
		// (get) Token: 0x06002E0E RID: 11790
		// (set) Token: 0x06002E0F RID: 11791
		[DispId(1122)]
		bool Display3DShading { [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016DB RID: 5851
		// (get) Token: 0x06002E10 RID: 11792
		// (set) Token: 0x06002E11 RID: 11793
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06002E12 RID: 11794
		// (set) Token: 0x06002E13 RID: 11795
		[DispId(1058)]
		string LinkedCell { [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002E14 RID: 11796
		[DispId(65567)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy31();

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06002E15 RID: 11797
		// (set) Token: 0x06002E16 RID: 11798
		[DispId(861)]
		object List { [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(861)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06002E17 RID: 11799
		[DispId(65569)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy33();

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x06002E18 RID: 11800
		// (set) Token: 0x06002E19 RID: 11801
		[DispId(847)]
		string ListFillRange { [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x06002E1A RID: 11802
		// (set) Token: 0x06002E1B RID: 11803
		[DispId(850)]
		int ListIndex { [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002E1C RID: 11804
		[DispId(65572)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x06002E1D RID: 11805
		[DispId(853)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveAllItems();

		// Token: 0x06002E1E RID: 11806
		[DispId(852)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x06002E1F RID: 11807
		// (set) Token: 0x06002E20 RID: 11808
		[DispId(1123)]
		object Selected { [DispId(1123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x06002E21 RID: 11809
		// (set) Token: 0x06002E22 RID: 11810
		[DispId(6)]
		int Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x06002E23 RID: 11811
		// (set) Token: 0x06002E24 RID: 11812
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x06002E25 RID: 11813
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x06002E26 RID: 11814
		// (set) Token: 0x06002E27 RID: 11815
		[DispId(848)]
		int DropDownLines { [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x06002E28 RID: 11816
		// (set) Token: 0x06002E29 RID: 11817
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002E2A RID: 11818
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DropDown Add([In] double Left, [In] double Top, [In] double Width, [In] double Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Editable);

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x06002E2B RID: 11819
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002E2C RID: 11820
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x06002E2D RID: 11821
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06002E2E RID: 11822
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
