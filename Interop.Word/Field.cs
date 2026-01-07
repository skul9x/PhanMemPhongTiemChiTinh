using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000106 RID: 262
	[TypeLibType(4288)]
	[Guid("0002092F-0000-0000-C000-000000000046")]
	[DefaultMember("Code")]
	[ComImport]
	public interface Field
	{
		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000875 RID: 2165
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000876 RID: 2166
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000877 RID: 2167
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000878 RID: 2168
		// (set) Token: 0x06000879 RID: 2169
		[DispId(0)]
		[IndexerName("Code")]
		Range Code { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600087A RID: 2170
		[DispId(1)]
		WdFieldType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600087B RID: 2171
		// (set) Token: 0x0600087C RID: 2172
		[DispId(2)]
		bool Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600087D RID: 2173
		[DispId(3)]
		WdFieldKind Kind { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600087E RID: 2174
		// (set) Token: 0x0600087F RID: 2175
		[DispId(4)]
		Range Result { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000880 RID: 2176
		// (set) Token: 0x06000881 RID: 2177
		[DispId(5)]
		string Data { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000882 RID: 2178
		[DispId(6)]
		Field Next { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000883 RID: 2179
		[DispId(7)]
		Field Previous { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000884 RID: 2180
		[DispId(8)]
		int Index { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000885 RID: 2181
		// (set) Token: 0x06000886 RID: 2182
		[DispId(9)]
		bool ShowCodes { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000887 RID: 2183
		[DispId(10)]
		LinkFormat LinkFormat { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000888 RID: 2184
		[DispId(11)]
		OLEFormat OLEFormat { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000889 RID: 2185
		[DispId(12)]
		InlineShape InlineShape { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600088A RID: 2186
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600088B RID: 2187
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Update();

		// Token: 0x0600088C RID: 2188
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x0600088D RID: 2189
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x0600088E RID: 2190
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoClick();

		// Token: 0x0600088F RID: 2191
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000890 RID: 2192
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000891 RID: 2193
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
