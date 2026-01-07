using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000153 RID: 339
	[TypeLibType(4288)]
	[Guid("0002099D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Hyperlink
	{
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06000F3B RID: 3899
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06000F3C RID: 3900
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06000F3D RID: 3901
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06000F3E RID: 3902
		[DispId(1003)]
		string Name { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06000F3F RID: 3903
		[DispId(1004)]
		string AddressOld { [TypeLibFunc(64)] [DispId(1004)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06000F40 RID: 3904
		[DispId(1005)]
		MsoHyperlinkType Type { [DispId(1005)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06000F41 RID: 3905
		[DispId(1006)]
		Range Range { [DispId(1006)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06000F42 RID: 3906
		[DispId(1007)]
		Shape Shape { [DispId(1007)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06000F43 RID: 3907
		[DispId(1008)]
		string SubAddressOld { [DispId(1008)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06000F44 RID: 3908
		[DispId(1009)]
		bool ExtraInfoRequired { [DispId(1009)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F45 RID: 3909
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000F46 RID: 3910
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Follow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x06000F47 RID: 3911
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x06000F48 RID: 3912
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNewDocument([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [In] bool EditNow, [In] bool Overwrite);

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06000F49 RID: 3913
		// (set) Token: 0x06000F4A RID: 3914
		[DispId(1100)]
		string Address { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06000F4B RID: 3915
		// (set) Token: 0x06000F4C RID: 3916
		[DispId(1101)]
		string SubAddress { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06000F4D RID: 3917
		// (set) Token: 0x06000F4E RID: 3918
		[DispId(1010)]
		string EmailSubject { [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1010)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06000F4F RID: 3919
		// (set) Token: 0x06000F50 RID: 3920
		[DispId(1011)]
		string ScreenTip { [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1011)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06000F51 RID: 3921
		// (set) Token: 0x06000F52 RID: 3922
		[DispId(1012)]
		string TextToDisplay { [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1012)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06000F53 RID: 3923
		// (set) Token: 0x06000F54 RID: 3924
		[DispId(1013)]
		string Target { [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1013)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
