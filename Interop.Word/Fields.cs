using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000105 RID: 261
	[DefaultMember("Item")]
	[Guid("00020930-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Fields : IEnumerable
	{
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000868 RID: 2152
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000869 RID: 2153
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600086A RID: 2154
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x0600086B RID: 2155
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x0600086C RID: 2156
		// (set) Token: 0x0600086D RID: 2157
		[DispId(2)]
		int Locked { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600086E RID: 2158
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600086F RID: 2159
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field Item([In] int Index);

		// Token: 0x06000870 RID: 2160
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleShowCodes();

		// Token: 0x06000871 RID: 2161
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Update();

		// Token: 0x06000872 RID: 2162
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unlink();

		// Token: 0x06000873 RID: 2163
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSource();

		// Token: 0x06000874 RID: 2164
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Field Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PreserveFormatting);
	}
}
