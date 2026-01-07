using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000103 RID: 259
	[Guid("00020931-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface LinkFormat
	{
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000846 RID: 2118
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000847 RID: 2119
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000848 RID: 2120
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000849 RID: 2121
		// (set) Token: 0x0600084A RID: 2122
		[DispId(1)]
		bool AutoUpdate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600084B RID: 2123
		[DispId(4)]
		string SourceName { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600084C RID: 2124
		[DispId(5)]
		string SourcePath { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x0600084D RID: 2125
		// (set) Token: 0x0600084E RID: 2126
		[DispId(13)]
		bool Locked { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600084F RID: 2127
		[DispId(16)]
		WdLinkType Type { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000850 RID: 2128
		// (set) Token: 0x06000851 RID: 2129
		[DispId(21)]
		string SourceFullName { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000852 RID: 2130
		// (set) Token: 0x06000853 RID: 2131
		[DispId(22)]
		bool SavePictureWithDocument { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000854 RID: 2132
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink();

		// Token: 0x06000855 RID: 2133
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
