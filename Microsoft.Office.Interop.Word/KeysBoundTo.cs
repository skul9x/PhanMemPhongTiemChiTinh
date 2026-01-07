using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014D RID: 333
	[Guid("00020997-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface KeysBoundTo : IEnumerable
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06000EF9 RID: 3833
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06000EFA RID: 3834
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06000EFB RID: 3835
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000EFC RID: 3836
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06000EFD RID: 3837
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06000EFE RID: 3838
		[DispId(3)]
		WdKeyCategory KeyCategory { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06000EFF RID: 3839
		[DispId(4)]
		string Command { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06000F00 RID: 3840
		[DispId(5)]
		string CommandParameter { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06000F01 RID: 3841
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700081A RID: 2074
		[DispId(0)]
		KeyBinding this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000F03 RID: 3843
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Key([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);
	}
}
