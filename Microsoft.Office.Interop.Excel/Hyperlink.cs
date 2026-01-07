using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000296 RID: 662
	[TypeLibType(4096)]
	[Guid("00024431-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface Hyperlink
	{
		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x0600374F RID: 14159
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06003750 RID: 14160
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06003751 RID: 14161
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x06003752 RID: 14162
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x06003753 RID: 14163
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x06003754 RID: 14164
		[DispId(1582)]
		Shape Shape { [DispId(1582)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x06003755 RID: 14165
		// (set) Token: 0x06003756 RID: 14166
		[DispId(1471)]
		string SubAddress { [DispId(1471)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1471)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x06003757 RID: 14167
		// (set) Token: 0x06003758 RID: 14168
		[DispId(236)]
		string Address { [DispId(236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(236)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x06003759 RID: 14169
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600375A RID: 14170
		[DispId(1476)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x0600375B RID: 14171
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600375C RID: 14172
		[DispId(1616)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x0600375D RID: 14173
		// (set) Token: 0x0600375E RID: 14174
		[DispId(1883)]
		string EmailSubject { [DispId(1883)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1883)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x0600375F RID: 14175
		// (set) Token: 0x06003760 RID: 14176
		[DispId(1881)]
		string ScreenTip { [DispId(1881)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1881)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x06003761 RID: 14177
		// (set) Token: 0x06003762 RID: 14178
		[DispId(1882)]
		string TextToDisplay { [DispId(1882)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1882)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003763 RID: 14179
		[DispId(1884)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [In] bool EditNow, [In] bool Overwrite);
	}
}
