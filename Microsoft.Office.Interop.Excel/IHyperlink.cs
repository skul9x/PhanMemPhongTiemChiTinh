using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017A RID: 378
	[TypeLibType(4112)]
	[Guid("00024431-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHyperlink
	{
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x0600192C RID: 6444
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x0600192D RID: 6445
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x0600192E RID: 6446
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600192F RID: 6447
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06001930 RID: 6448
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06001931 RID: 6449
		[DispId(1582)]
		Shape Shape { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06001932 RID: 6450
		// (set) Token: 0x06001933 RID: 6451
		[DispId(1471)]
		string SubAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001934 RID: 6452
		// (set) Token: 0x06001935 RID: 6453
		[DispId(236)]
		string Address { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001936 RID: 6454
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001937 RID: 6455
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x06001938 RID: 6456
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001939 RID: 6457
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x0600193A RID: 6458
		// (set) Token: 0x0600193B RID: 6459
		[DispId(1883)]
		string EmailSubject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x0600193C RID: 6460
		// (set) Token: 0x0600193D RID: 6461
		[DispId(1881)]
		string ScreenTip { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x0600193E RID: 6462
		// (set) Token: 0x0600193F RID: 6463
		[DispId(1882)]
		string TextToDisplay { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001940 RID: 6464
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [In] bool EditNow, [In] bool Overwrite);
	}
}
