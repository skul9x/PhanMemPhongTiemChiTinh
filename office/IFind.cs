using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200007C RID: 124
	[TypeLibType(4288)]
	[DefaultMember("SearchPath")]
	[Guid("000C0337-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IFind
	{
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000499 RID: 1177
		// (set) Token: 0x060004AF RID: 1199
		[DispId(0)]
		[IndexerName("SearchPath")]
		string SearchPath { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600049A RID: 1178
		// (set) Token: 0x060004B0 RID: 1200
		[DispId(1610743809)]
		string Name { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600049B RID: 1179
		// (set) Token: 0x060004B1 RID: 1201
		[DispId(1610743810)]
		bool SubDir { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600049C RID: 1180
		// (set) Token: 0x060004B2 RID: 1202
		[DispId(1610743811)]
		string Title { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600049D RID: 1181
		// (set) Token: 0x060004B3 RID: 1203
		[DispId(1610743812)]
		string Author { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600049E RID: 1182
		// (set) Token: 0x060004B4 RID: 1204
		[DispId(1610743813)]
		string Keywords { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600049F RID: 1183
		// (set) Token: 0x060004B5 RID: 1205
		[DispId(1610743814)]
		string Subject { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060004A0 RID: 1184
		// (set) Token: 0x060004B6 RID: 1206
		[DispId(1610743815)]
		MsoFileFindOptions Options { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060004A1 RID: 1185
		// (set) Token: 0x060004B7 RID: 1207
		[DispId(1610743816)]
		bool MatchCase { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060004A2 RID: 1186
		// (set) Token: 0x060004B8 RID: 1208
		[DispId(1610743817)]
		string Text { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060004A3 RID: 1187
		// (set) Token: 0x060004B9 RID: 1209
		[DispId(1610743818)]
		bool PatternMatch { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060004A4 RID: 1188
		// (set) Token: 0x060004BA RID: 1210
		[DispId(1610743819)]
		object DateSavedFrom { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060004A5 RID: 1189
		// (set) Token: 0x060004BB RID: 1211
		[DispId(1610743820)]
		object DateSavedTo { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060004A6 RID: 1190
		// (set) Token: 0x060004BC RID: 1212
		[DispId(1610743821)]
		string SavedBy { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060004A7 RID: 1191
		// (set) Token: 0x060004BD RID: 1213
		[DispId(1610743822)]
		object DateCreatedFrom { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060004A8 RID: 1192
		// (set) Token: 0x060004BE RID: 1214
		[DispId(1610743823)]
		object DateCreatedTo { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060004A9 RID: 1193
		// (set) Token: 0x060004BF RID: 1215
		[DispId(1610743824)]
		MsoFileFindView View { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060004AA RID: 1194
		// (set) Token: 0x060004C0 RID: 1216
		[DispId(1610743825)]
		MsoFileFindSortBy SortBy { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060004AB RID: 1195
		// (set) Token: 0x060004C1 RID: 1217
		[DispId(1610743826)]
		MsoFileFindListBy ListBy { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060004AC RID: 1196
		// (set) Token: 0x060004C2 RID: 1218
		[DispId(1610743827)]
		int SelectedFile { [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060004AD RID: 1197
		[DispId(1610743828)]
		IFoundFiles Results { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004AE RID: 1198
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();

		// Token: 0x060004C3 RID: 1219
		[DispId(1610743850)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x060004C4 RID: 1220
		[DispId(1610743851)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x060004C5 RID: 1221
		[DispId(1610743852)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x060004C6 RID: 1222
		[DispId(1610743853)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060004C7 RID: 1223
		// (set) Token: 0x060004C8 RID: 1224
		[DispId(1610743854)]
		int FileType { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
