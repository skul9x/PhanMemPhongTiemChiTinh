using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B8 RID: 440
	[TypeLibType(4288)]
	[Guid("0002444C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CubeField
	{
		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06001EDC RID: 7900
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06001EDD RID: 7901
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06001EDE RID: 7902
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06001EDF RID: 7903
		[DispId(1918)]
		XlCubeFieldType CubeFieldType { [DispId(1918)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06001EE0 RID: 7904
		[DispId(2667)]
		string _Caption { [TypeLibFunc(1088)] [DispId(2667)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06001EE1 RID: 7905
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06001EE2 RID: 7906
		[DispId(6)]
		string Value { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06001EE3 RID: 7907
		// (set) Token: 0x06001EE4 RID: 7908
		[DispId(134)]
		XlPivotFieldOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06001EE5 RID: 7909
		// (set) Token: 0x06001EE6 RID: 7910
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06001EE7 RID: 7911
		[DispId(1919)]
		TreeviewControl TreeviewControl { [DispId(1919)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06001EE8 RID: 7912
		// (set) Token: 0x06001EE9 RID: 7913
		[DispId(1508)]
		bool DragToColumn { [DispId(1508)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1508)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06001EEA RID: 7914
		// (set) Token: 0x06001EEB RID: 7915
		[DispId(1509)]
		bool DragToHide { [DispId(1509)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1509)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06001EEC RID: 7916
		// (set) Token: 0x06001EED RID: 7917
		[DispId(1510)]
		bool DragToPage { [DispId(1510)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1510)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06001EEE RID: 7918
		// (set) Token: 0x06001EEF RID: 7919
		[DispId(1511)]
		bool DragToRow { [DispId(1511)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1511)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06001EF0 RID: 7920
		// (set) Token: 0x06001EF1 RID: 7921
		[DispId(1844)]
		bool DragToData { [DispId(1844)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1844)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06001EF2 RID: 7922
		// (set) Token: 0x06001EF3 RID: 7923
		[DispId(1920)]
		int HiddenLevels { [DispId(1920)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1920)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06001EF4 RID: 7924
		[DispId(2181)]
		bool HasMemberProperties { [DispId(2181)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06001EF5 RID: 7925
		// (set) Token: 0x06001EF6 RID: 7926
		[DispId(1848)]
		XlLayoutFormType LayoutForm { [DispId(1848)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1848)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06001EF7 RID: 7927
		[DispId(718)]
		PivotFields PivotFields { [DispId(718)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001EF8 RID: 7928
		[TypeLibFunc(1088)]
		[DispId(2182)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMemberPropertyField([MarshalAs(UnmanagedType.BStr)] [In] string Property, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PropertyOrder);

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06001EF9 RID: 7929
		// (set) Token: 0x06001EFA RID: 7930
		[DispId(2184)]
		bool EnableMultiplePageItems { [DispId(2184)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2184)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06001EFB RID: 7931
		// (set) Token: 0x06001EFC RID: 7932
		[DispId(1846)]
		XlSubtototalLocationType LayoutSubtotalLocation { [DispId(1846)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1846)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06001EFD RID: 7933
		// (set) Token: 0x06001EFE RID: 7934
		[DispId(2185)]
		bool ShowInFieldList { [DispId(2185)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2185)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001EFF RID: 7935
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001F00 RID: 7936
		[DispId(2668)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMemberPropertyFieldEx([MarshalAs(UnmanagedType.BStr)] [In] string Property, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PropertyOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PropertyDisplayedIn);

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06001F01 RID: 7937
		// (set) Token: 0x06001F02 RID: 7938
		[DispId(2587)]
		bool IncludeNewItemsInFilter { [DispId(2587)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2587)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06001F03 RID: 7939
		[DispId(2670)]
		XlCubeFieldSubType CubeFieldSubType { [DispId(2670)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06001F04 RID: 7940
		[DispId(2593)]
		bool AllItemsVisible { [DispId(2593)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001F05 RID: 7941
		[DispId(2594)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearManualFilter();

		// Token: 0x06001F06 RID: 7942
		[DispId(2671)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreatePivotFields();

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06001F07 RID: 7943
		// (set) Token: 0x06001F08 RID: 7944
		[DispId(1852)]
		string CurrentPageName { [DispId(1852)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1852)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06001F09 RID: 7945
		[DispId(2672)]
		bool IsDate { [DispId(2672)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06001F0A RID: 7946
		// (set) Token: 0x06001F0B RID: 7947
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
