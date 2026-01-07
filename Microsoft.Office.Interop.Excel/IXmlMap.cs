using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E6 RID: 486
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[Guid("0002447B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IXmlMap
	{
		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06002114 RID: 8468
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06002115 RID: 8469
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06002116 RID: 8470
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06002117 RID: 8471
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06002118 RID: 8472
		// (set) Token: 0x06002119 RID: 8473
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x0600211A RID: 8474
		[DispId(2334)]
		bool IsExportable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600211B RID: 8475
		// (set) Token: 0x0600211C RID: 8476
		[DispId(2335)]
		bool ShowImportExportValidationErrors { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600211D RID: 8477
		// (set) Token: 0x0600211E RID: 8478
		[DispId(2336)]
		bool SaveDataSourceDefinition { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x0600211F RID: 8479
		// (set) Token: 0x06002120 RID: 8480
		[DispId(1868)]
		bool AdjustColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002121 RID: 8481
		// (set) Token: 0x06002122 RID: 8482
		[DispId(2337)]
		bool PreserveColumnFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06002123 RID: 8483
		// (set) Token: 0x06002124 RID: 8484
		[DispId(2338)]
		bool PreserveNumberFormatting { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06002125 RID: 8485
		// (set) Token: 0x06002126 RID: 8486
		[DispId(2339)]
		bool AppendOnImport { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06002127 RID: 8487
		[DispId(2340)]
		string RootElementName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06002128 RID: 8488
		[DispId(2341)]
		XmlNamespace RootElementNamespace { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06002129 RID: 8489
		[DispId(2342)]
		XmlSchemas Schemas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x0600212A RID: 8490
		[DispId(2343)]
		XmlDataBinding DataBinding { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600212B RID: 8491
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600212C RID: 8492
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult Import([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600212D RID: 8493
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult ImportXml([MarshalAs(UnmanagedType.BStr)] [In] string XmlData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600212E RID: 8494
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlExportResult Export([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite);

		// Token: 0x0600212F RID: 8495
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlExportResult ExportXml([MarshalAs(UnmanagedType.BStr)] out string Data);

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06002130 RID: 8496
		[DispId(2544)]
		WorkbookConnection WorkbookConnection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
