using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200007C RID: 124
	[DefaultMember("SearchPath")]
	[TypeLibType(4288)]
	[Guid("000C0337-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IFind
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600046E RID: 1134
		// (set) Token: 0x06000484 RID: 1156
		[DispId(0)]
		[IndexerName("SearchPath")]
		string SearchPath { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600046F RID: 1135
		// (set) Token: 0x06000485 RID: 1157
		[DispId(1610743809)]
		string Name { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000470 RID: 1136
		// (set) Token: 0x06000486 RID: 1158
		[DispId(1610743810)]
		bool SubDir { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000471 RID: 1137
		// (set) Token: 0x06000487 RID: 1159
		[DispId(1610743811)]
		string Title { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000472 RID: 1138
		// (set) Token: 0x06000488 RID: 1160
		[DispId(1610743812)]
		string Author { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000473 RID: 1139
		// (set) Token: 0x06000489 RID: 1161
		[DispId(1610743813)]
		string Keywords { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000474 RID: 1140
		// (set) Token: 0x0600048A RID: 1162
		[DispId(1610743814)]
		string Subject { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000475 RID: 1141
		// (set) Token: 0x0600048B RID: 1163
		[DispId(1610743815)]
		MsoFileFindOptions Options { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000476 RID: 1142
		// (set) Token: 0x0600048C RID: 1164
		[DispId(1610743816)]
		bool MatchCase { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000477 RID: 1143
		// (set) Token: 0x0600048D RID: 1165
		[DispId(1610743817)]
		string Text { [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743817)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000478 RID: 1144
		// (set) Token: 0x0600048E RID: 1166
		[DispId(1610743818)]
		bool PatternMatch { [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743818)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000479 RID: 1145
		// (set) Token: 0x0600048F RID: 1167
		[DispId(1610743819)]
		object DateSavedFrom { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600047A RID: 1146
		// (set) Token: 0x06000490 RID: 1168
		[DispId(1610743820)]
		object DateSavedTo { [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743820)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600047B RID: 1147
		// (set) Token: 0x06000491 RID: 1169
		[DispId(1610743821)]
		string SavedBy { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600047C RID: 1148
		// (set) Token: 0x06000492 RID: 1170
		[DispId(1610743822)]
		object DateCreatedFrom { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600047D RID: 1149
		// (set) Token: 0x06000493 RID: 1171
		[DispId(1610743823)]
		object DateCreatedTo { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600047E RID: 1150
		// (set) Token: 0x06000494 RID: 1172
		[DispId(1610743824)]
		MsoFileFindView View { [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600047F RID: 1151
		// (set) Token: 0x06000495 RID: 1173
		[DispId(1610743825)]
		MsoFileFindSortBy SortBy { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000480 RID: 1152
		// (set) Token: 0x06000496 RID: 1174
		[DispId(1610743826)]
		MsoFileFindListBy ListBy { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000481 RID: 1153
		// (set) Token: 0x06000497 RID: 1175
		[DispId(1610743827)]
		int SelectedFile { [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743827)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000482 RID: 1154
		[DispId(1610743828)]
		IFoundFiles Results { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000483 RID: 1155
		[DispId(1610743829)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();

		// Token: 0x06000498 RID: 1176
		[DispId(1610743850)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x06000499 RID: 1177
		[DispId(1610743851)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x0600049A RID: 1178
		[DispId(1610743852)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x0600049B RID: 1179
		[DispId(1610743853)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string bstrQueryName);

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600049C RID: 1180
		// (set) Token: 0x0600049D RID: 1181
		[DispId(1610743854)]
		int FileType { [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743854)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
