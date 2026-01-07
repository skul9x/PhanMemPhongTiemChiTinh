using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000086 RID: 134
	[Guid("000C0332-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FileSearch : _IMsoDispObj
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060004B1 RID: 1201
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060004B2 RID: 1202
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060004B3 RID: 1203
		// (set) Token: 0x060004B4 RID: 1204
		[DispId(1)]
		bool SearchSubFolders { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060004B5 RID: 1205
		// (set) Token: 0x060004B6 RID: 1206
		[DispId(2)]
		bool MatchTextExactly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060004B7 RID: 1207
		// (set) Token: 0x060004B8 RID: 1208
		[DispId(3)]
		bool MatchAllWordForms { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060004B9 RID: 1209
		// (set) Token: 0x060004BA RID: 1210
		[DispId(4)]
		string FileName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060004BB RID: 1211
		// (set) Token: 0x060004BC RID: 1212
		[DispId(5)]
		MsoFileType FileType { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060004BD RID: 1213
		// (set) Token: 0x060004BE RID: 1214
		[DispId(6)]
		MsoLastModified LastModified { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060004BF RID: 1215
		// (set) Token: 0x060004C0 RID: 1216
		[DispId(7)]
		string TextOrProperty { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060004C1 RID: 1217
		// (set) Token: 0x060004C2 RID: 1218
		[DispId(8)]
		string LookIn { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060004C3 RID: 1219
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Execute([In] MsoSortBy SortBy = MsoSortBy.msoSortByFileName, [In] MsoSortOrder SortOrder = MsoSortOrder.msoSortOrderAscending, [In] bool AlwaysAccurate = true);

		// Token: 0x060004C4 RID: 1220
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewSearch();

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060004C5 RID: 1221
		[DispId(11)]
		FoundFiles FoundFiles { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060004C6 RID: 1222
		[DispId(12)]
		PropertyTests PropertyTests { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
