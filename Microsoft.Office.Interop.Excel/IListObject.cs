using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DC RID: 476
	[DefaultMember("_Default")]
	[Guid("00024471-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IListObject
	{
		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06002097 RID: 8343
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06002098 RID: 8344
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06002099 RID: 8345
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600209A RID: 8346
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600209B RID: 8347
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Publish([MarshalAs(UnmanagedType.Struct)] [In] object Target, [In] bool LinkSource);

		// Token: 0x0600209C RID: 8348
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x0600209D RID: 8349
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x0600209E RID: 8350
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlist();

		// Token: 0x0600209F RID: 8351
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateChanges([In] XlListConflict iConflictType = XlListConflict.xlListConflictDialog);

		// Token: 0x060020A0 RID: 8352
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060020A1 RID: 8353
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060020A2 RID: 8354
		[DispId(2312)]
		bool Active { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060020A3 RID: 8355
		[DispId(705)]
		Range DataBodyRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060020A4 RID: 8356
		[DispId(1774)]
		bool DisplayRightToLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060020A5 RID: 8357
		[DispId(2313)]
		Range HeaderRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060020A6 RID: 8358
		[DispId(2314)]
		Range InsertRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060020A7 RID: 8359
		[DispId(2315)]
		ListColumns ListColumns { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x060020A8 RID: 8360
		[DispId(2316)]
		ListRows ListRows { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x060020A9 RID: 8361
		// (set) Token: 0x060020AA RID: 8362
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060020AB RID: 8363
		[DispId(1386)]
		QueryTable QueryTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060020AC RID: 8364
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x060020AD RID: 8365
		// (set) Token: 0x060020AE RID: 8366
		[DispId(2317)]
		bool ShowAutoFilter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x060020AF RID: 8367
		// (set) Token: 0x060020B0 RID: 8368
		[DispId(2318)]
		bool ShowTotals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x060020B1 RID: 8369
		[DispId(685)]
		XlListObjectSourceType SourceType { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x060020B2 RID: 8370
		[DispId(2319)]
		Range TotalsRowRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x060020B3 RID: 8371
		[DispId(2320)]
		string SharePointURL { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x060020B4 RID: 8372
		[DispId(2253)]
		XmlMap XmlMap { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x060020B5 RID: 8373
		// (set) Token: 0x060020B6 RID: 8374
		[DispId(2677)]
		string DisplayName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x060020B7 RID: 8375
		// (set) Token: 0x060020B8 RID: 8376
		[DispId(2678)]
		bool ShowHeaders { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x060020B9 RID: 8377
		[DispId(793)]
		AutoFilter AutoFilter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x060020BA RID: 8378
		// (set) Token: 0x060020BB RID: 8379
		[DispId(1504)]
		object TableStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x060020BC RID: 8380
		// (set) Token: 0x060020BD RID: 8381
		[DispId(2679)]
		bool ShowTableStyleFirstColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x060020BE RID: 8382
		// (set) Token: 0x060020BF RID: 8383
		[DispId(2563)]
		bool ShowTableStyleLastColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x060020C0 RID: 8384
		// (set) Token: 0x060020C1 RID: 8385
		[DispId(2564)]
		bool ShowTableStyleRowStripes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x060020C2 RID: 8386
		// (set) Token: 0x060020C3 RID: 8387
		[DispId(2565)]
		bool ShowTableStyleColumnStripes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x060020C4 RID: 8388
		[DispId(880)]
		Sort Sort { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x060020C5 RID: 8389
		// (set) Token: 0x060020C6 RID: 8390
		[DispId(910)]
		string Comment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060020C7 RID: 8391
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportToVisio();
	}
}
