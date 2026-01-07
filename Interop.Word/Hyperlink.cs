using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000153 RID: 339
	[TypeLibType(4288)]
	[Guid("0002099D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Hyperlink
	{
		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000D3F RID: 3391
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000D40 RID: 3392
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000D41 RID: 3393
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000D42 RID: 3394
		[DispId(1003)]
		string Name { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000D43 RID: 3395
		[DispId(1004)]
		string AddressOld { [DispId(1004)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000D44 RID: 3396
		[DispId(1005)]
		MsoHyperlinkType Type { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000D45 RID: 3397
		[DispId(1006)]
		Range Range { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000D46 RID: 3398
		[DispId(1007)]
		Shape Shape { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000D47 RID: 3399
		[DispId(1008)]
		string SubAddressOld { [TypeLibFunc(64)] [DispId(1008)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000D48 RID: 3400
		[DispId(1009)]
		bool ExtraInfoRequired { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D49 RID: 3401
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000D4A RID: 3402
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x06000D4B RID: 3403
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x06000D4C RID: 3404
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] bool EditNow, [In] bool Overwrite);

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000D4D RID: 3405
		// (set) Token: 0x06000D4E RID: 3406
		[DispId(1100)]
		string Address { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000D4F RID: 3407
		// (set) Token: 0x06000D50 RID: 3408
		[DispId(1101)]
		string SubAddress { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000D51 RID: 3409
		// (set) Token: 0x06000D52 RID: 3410
		[DispId(1010)]
		string EmailSubject { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000D53 RID: 3411
		// (set) Token: 0x06000D54 RID: 3412
		[DispId(1011)]
		string ScreenTip { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000D55 RID: 3413
		// (set) Token: 0x06000D56 RID: 3414
		[DispId(1012)]
		string TextToDisplay { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000D57 RID: 3415
		// (set) Token: 0x06000D58 RID: 3416
		[DispId(1013)]
		string Target { [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
