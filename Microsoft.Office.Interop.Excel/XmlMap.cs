using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002FC RID: 764
	[DefaultMember("_Default")]
	[InterfaceType(2)]
	[Guid("0002447B-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface XmlMap
	{
		// Token: 0x17001FA9 RID: 8105
		// (get) Token: 0x06003EA5 RID: 16037
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FAA RID: 8106
		// (get) Token: 0x06003EA6 RID: 16038
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FAB RID: 8107
		// (get) Token: 0x06003EA7 RID: 16039
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FAC RID: 8108
		// (get) Token: 0x06003EA8 RID: 16040
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001FAD RID: 8109
		// (get) Token: 0x06003EA9 RID: 16041
		// (set) Token: 0x06003EAA RID: 16042
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001FAE RID: 8110
		// (get) Token: 0x06003EAB RID: 16043
		[DispId(2334)]
		bool IsExportable { [DispId(2334)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FAF RID: 8111
		// (get) Token: 0x06003EAC RID: 16044
		// (set) Token: 0x06003EAD RID: 16045
		[DispId(2335)]
		bool ShowImportExportValidationErrors { [DispId(2335)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2335)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB0 RID: 8112
		// (get) Token: 0x06003EAE RID: 16046
		// (set) Token: 0x06003EAF RID: 16047
		[DispId(2336)]
		bool SaveDataSourceDefinition { [DispId(2336)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2336)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB1 RID: 8113
		// (get) Token: 0x06003EB0 RID: 16048
		// (set) Token: 0x06003EB1 RID: 16049
		[DispId(1868)]
		bool AdjustColumnWidth { [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1868)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB2 RID: 8114
		// (get) Token: 0x06003EB2 RID: 16050
		// (set) Token: 0x06003EB3 RID: 16051
		[DispId(2337)]
		bool PreserveColumnFilter { [DispId(2337)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2337)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB3 RID: 8115
		// (get) Token: 0x06003EB4 RID: 16052
		// (set) Token: 0x06003EB5 RID: 16053
		[DispId(2338)]
		bool PreserveNumberFormatting { [DispId(2338)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2338)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB4 RID: 8116
		// (get) Token: 0x06003EB6 RID: 16054
		// (set) Token: 0x06003EB7 RID: 16055
		[DispId(2339)]
		bool AppendOnImport { [DispId(2339)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2339)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FB5 RID: 8117
		// (get) Token: 0x06003EB8 RID: 16056
		[DispId(2340)]
		string RootElementName { [DispId(2340)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001FB6 RID: 8118
		// (get) Token: 0x06003EB9 RID: 16057
		[DispId(2341)]
		XmlNamespace RootElementNamespace { [DispId(2341)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FB7 RID: 8119
		// (get) Token: 0x06003EBA RID: 16058
		[DispId(2342)]
		XmlSchemas Schemas { [DispId(2342)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FB8 RID: 8120
		// (get) Token: 0x06003EBB RID: 16059
		[DispId(2343)]
		XmlDataBinding DataBinding { [DispId(2343)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003EBC RID: 16060
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003EBD RID: 16061
		[DispId(917)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult Import([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06003EBE RID: 16062
		[DispId(2344)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult ImportXml([MarshalAs(UnmanagedType.BStr)] [In] string XmlData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06003EBF RID: 16063
		[DispId(1414)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlExportResult Export([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x06003EC0 RID: 16064
		[DispId(2346)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlExportResult ExportXml([MarshalAs(UnmanagedType.BStr)] out string Data);

		// Token: 0x17001FB9 RID: 8121
		// (get) Token: 0x06003EC1 RID: 16065
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [DispId(2544)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
