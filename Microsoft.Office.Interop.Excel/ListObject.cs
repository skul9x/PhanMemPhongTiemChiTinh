using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F2 RID: 754
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024471-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ListObject
	{
		// Token: 0x17001F4E RID: 8014
		// (get) Token: 0x06003E28 RID: 15912
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F4F RID: 8015
		// (get) Token: 0x06003E29 RID: 15913
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F50 RID: 8016
		// (get) Token: 0x06003E2A RID: 15914
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003E2B RID: 15915
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003E2C RID: 15916
		[DispId(1895)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Publish([MarshalAs(UnmanagedType.Struct)] [In] object Target, [In] bool LinkSource);

		// Token: 0x06003E2D RID: 15917
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06003E2E RID: 15918
		[DispId(2308)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x06003E2F RID: 15919
		[DispId(2309)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unlist();

		// Token: 0x06003E30 RID: 15920
		[DispId(2310)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void UpdateChanges([In] XlListConflict iConflictType = XlListConflict.xlListConflictDialog);

		// Token: 0x06003E31 RID: 15921
		[DispId(256)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Resize([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x17001F51 RID: 8017
		// (get) Token: 0x06003E32 RID: 15922
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F52 RID: 8018
		// (get) Token: 0x06003E33 RID: 15923
		[DispId(2312)]
		bool Active { [DispId(2312)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F53 RID: 8019
		// (get) Token: 0x06003E34 RID: 15924
		[DispId(705)]
		Range DataBodyRange { [DispId(705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F54 RID: 8020
		// (get) Token: 0x06003E35 RID: 15925
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F55 RID: 8021
		// (get) Token: 0x06003E36 RID: 15926
		[DispId(2313)]
		Range HeaderRowRange { [DispId(2313)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F56 RID: 8022
		// (get) Token: 0x06003E37 RID: 15927
		[DispId(2314)]
		Range InsertRowRange { [DispId(2314)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F57 RID: 8023
		// (get) Token: 0x06003E38 RID: 15928
		[DispId(2315)]
		ListColumns ListColumns { [DispId(2315)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F58 RID: 8024
		// (get) Token: 0x06003E39 RID: 15929
		[DispId(2316)]
		ListRows ListRows { [DispId(2316)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F59 RID: 8025
		// (get) Token: 0x06003E3A RID: 15930
		// (set) Token: 0x06003E3B RID: 15931
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001F5A RID: 8026
		// (get) Token: 0x06003E3C RID: 15932
		[DispId(1386)]
		QueryTable QueryTable { [DispId(1386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F5B RID: 8027
		// (get) Token: 0x06003E3D RID: 15933
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F5C RID: 8028
		// (get) Token: 0x06003E3E RID: 15934
		// (set) Token: 0x06003E3F RID: 15935
		[DispId(2317)]
		bool ShowAutoFilter { [DispId(2317)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2317)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F5D RID: 8029
		// (get) Token: 0x06003E40 RID: 15936
		// (set) Token: 0x06003E41 RID: 15937
		[DispId(2318)]
		bool ShowTotals { [DispId(2318)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2318)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F5E RID: 8030
		// (get) Token: 0x06003E42 RID: 15938
		[DispId(685)]
		XlListObjectSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F5F RID: 8031
		// (get) Token: 0x06003E43 RID: 15939
		[DispId(2319)]
		Range TotalsRowRange { [DispId(2319)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F60 RID: 8032
		// (get) Token: 0x06003E44 RID: 15940
		[DispId(2320)]
		string SharePointURL { [DispId(2320)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F61 RID: 8033
		// (get) Token: 0x06003E45 RID: 15941
		[DispId(2253)]
		XmlMap XmlMap { [DispId(2253)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F62 RID: 8034
		// (get) Token: 0x06003E46 RID: 15942
		// (set) Token: 0x06003E47 RID: 15943
		[DispId(2677)]
		string DisplayName { [DispId(2677)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2677)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001F63 RID: 8035
		// (get) Token: 0x06003E48 RID: 15944
		// (set) Token: 0x06003E49 RID: 15945
		[DispId(2678)]
		bool ShowHeaders { [DispId(2678)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2678)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F64 RID: 8036
		// (get) Token: 0x06003E4A RID: 15946
		[DispId(793)]
		AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F65 RID: 8037
		// (get) Token: 0x06003E4B RID: 15947
		// (set) Token: 0x06003E4C RID: 15948
		[DispId(1504)]
		object TableStyle { [DispId(1504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1504)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001F66 RID: 8038
		// (get) Token: 0x06003E4D RID: 15949
		// (set) Token: 0x06003E4E RID: 15950
		[DispId(2679)]
		bool ShowTableStyleFirstColumn { [DispId(2679)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2679)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F67 RID: 8039
		// (get) Token: 0x06003E4F RID: 15951
		// (set) Token: 0x06003E50 RID: 15952
		[DispId(2563)]
		bool ShowTableStyleLastColumn { [DispId(2563)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2563)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F68 RID: 8040
		// (get) Token: 0x06003E51 RID: 15953
		// (set) Token: 0x06003E52 RID: 15954
		[DispId(2564)]
		bool ShowTableStyleRowStripes { [DispId(2564)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2564)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F69 RID: 8041
		// (get) Token: 0x06003E53 RID: 15955
		// (set) Token: 0x06003E54 RID: 15956
		[DispId(2565)]
		bool ShowTableStyleColumnStripes { [DispId(2565)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2565)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F6A RID: 8042
		// (get) Token: 0x06003E55 RID: 15957
		[DispId(880)]
		Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F6B RID: 8043
		// (get) Token: 0x06003E56 RID: 15958
		// (set) Token: 0x06003E57 RID: 15959
		[DispId(910)]
		string Comment { [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(910)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003E58 RID: 15960
		[DispId(2680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ExportToVisio();
	}
}
