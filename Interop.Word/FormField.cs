using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200010D RID: 269
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("00020928-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FormField
	{
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060008F7 RID: 2295
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060008F8 RID: 2296
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060008F9 RID: 2297
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060008FA RID: 2298
		[DispId(0)]
		[IndexerName("Type")]
		WdFieldType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060008FB RID: 2299
		// (set) Token: 0x060008FC RID: 2300
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060008FD RID: 2301
		// (set) Token: 0x060008FE RID: 2302
		[DispId(3)]
		string EntryMacro { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060008FF RID: 2303
		// (set) Token: 0x06000900 RID: 2304
		[DispId(4)]
		string ExitMacro { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000901 RID: 2305
		// (set) Token: 0x06000902 RID: 2306
		[DispId(5)]
		bool OwnHelp { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000903 RID: 2307
		// (set) Token: 0x06000904 RID: 2308
		[DispId(6)]
		bool OwnStatus { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000905 RID: 2309
		// (set) Token: 0x06000906 RID: 2310
		[DispId(7)]
		string HelpText { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000907 RID: 2311
		// (set) Token: 0x06000908 RID: 2312
		[DispId(8)]
		string StatusText { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000909 RID: 2313
		// (set) Token: 0x0600090A RID: 2314
		[DispId(9)]
		bool Enabled { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600090B RID: 2315
		// (set) Token: 0x0600090C RID: 2316
		[DispId(10)]
		string Result { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600090D RID: 2317
		[DispId(11)]
		TextInput TextInput { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600090E RID: 2318
		[DispId(12)]
		CheckBox CheckBox { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600090F RID: 2319
		[DispId(13)]
		DropDown DropDown { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000910 RID: 2320
		[DispId(14)]
		FormField Next { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000911 RID: 2321
		[DispId(15)]
		FormField Previous { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000912 RID: 2322
		// (set) Token: 0x06000913 RID: 2323
		[DispId(16)]
		bool CalculateOnExit { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000914 RID: 2324
		[DispId(17)]
		Range Range { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000915 RID: 2325
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000916 RID: 2326
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000917 RID: 2327
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000918 RID: 2328
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
