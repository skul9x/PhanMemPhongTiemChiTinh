using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000101 RID: 257
	[Guid("00020935-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface System
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000818 RID: 2072
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000819 RID: 2073
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600081A RID: 2074
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600081B RID: 2075
		[DispId(1)]
		string OperatingSystem { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600081C RID: 2076
		[DispId(2)]
		string ProcessorType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600081D RID: 2077
		[DispId(3)]
		string Version { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600081E RID: 2078
		[DispId(4)]
		int FreeDiskSpace { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600081F RID: 2079
		[DispId(5)]
		WdCountry Country { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000820 RID: 2080
		[DispId(6)]
		string LanguageDesignation { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000821 RID: 2081
		[DispId(7)]
		int HorizontalResolution { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000822 RID: 2082
		[DispId(8)]
		int VerticalResolution { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000823 RID: 2083
		// (set) Token: 0x06000824 RID: 2084
		[DispId(9)]
		string ProfileString { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000825 RID: 2085
		// (set) Token: 0x06000826 RID: 2086
		[DispId(10)]
		string PrivateProfileString { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000827 RID: 2087
		[DispId(11)]
		bool MathCoprocessorInstalled { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000828 RID: 2088
		[DispId(12)]
		string ComputerType { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000829 RID: 2089
		[DispId(14)]
		string MacintoshName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x0600082A RID: 2090
		[DispId(15)]
		bool QuickDrawInstalled { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x0600082B RID: 2091
		// (set) Token: 0x0600082C RID: 2092
		[DispId(16)]
		WdCursorType Cursor { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600082D RID: 2093
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MSInfo();

		// Token: 0x0600082E RID: 2094
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Connect([MarshalAs(UnmanagedType.BStr)] [In] string Path, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Drive, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);
	}
}
