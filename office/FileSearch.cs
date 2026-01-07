using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000086 RID: 134
	[TypeLibType(4160)]
	[Guid("000C0332-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileSearch : _IMsoDispObj
	{
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060004DC RID: 1244
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060004DD RID: 1245
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060004DE RID: 1246
		// (set) Token: 0x060004DF RID: 1247
		[DispId(1)]
		bool SearchSubFolders { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060004E0 RID: 1248
		// (set) Token: 0x060004E1 RID: 1249
		[DispId(2)]
		bool MatchTextExactly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060004E2 RID: 1250
		// (set) Token: 0x060004E3 RID: 1251
		[DispId(3)]
		bool MatchAllWordForms { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060004E4 RID: 1252
		// (set) Token: 0x060004E5 RID: 1253
		[DispId(4)]
		string FileName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060004E6 RID: 1254
		// (set) Token: 0x060004E7 RID: 1255
		[DispId(5)]
		MsoFileType FileType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060004E8 RID: 1256
		// (set) Token: 0x060004E9 RID: 1257
		[DispId(6)]
		MsoLastModified LastModified { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060004EA RID: 1258
		// (set) Token: 0x060004EB RID: 1259
		[DispId(7)]
		string TextOrProperty { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060004EC RID: 1260
		// (set) Token: 0x060004ED RID: 1261
		[DispId(8)]
		string LookIn { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060004EE RID: 1262
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Execute([In] MsoSortBy SortBy = MsoSortBy.msoSortByFileName, [In] MsoSortOrder SortOrder = MsoSortOrder.msoSortOrderAscending, [In] bool AlwaysAccurate = true);

		// Token: 0x060004EF RID: 1263
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewSearch();

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060004F0 RID: 1264
		[DispId(11)]
		FoundFiles FoundFiles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060004F1 RID: 1265
		[DispId(12)]
		PropertyTests PropertyTests { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060004F2 RID: 1266
		[DispId(13)]
		SearchScopes SearchScopes { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060004F3 RID: 1267
		[DispId(14)]
		SearchFolders SearchFolders { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060004F4 RID: 1268
		[DispId(16)]
		FileTypes FileTypes { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004F5 RID: 1269
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshScopes();
	}
}
