using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014C RID: 332
	[TypeLibType(4288)]
	[Guid("00020996-0000-0000-C000-000000000046")]
	[ComImport]
	public interface KeyBindings : IEnumerable
	{
		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06000EEF RID: 3823
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06000EF0 RID: 3824
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06000EF1 RID: 3825
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000EF2 RID: 3826
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06000EF3 RID: 3827
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06000EF4 RID: 3828
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000811 RID: 2065
		[DispId(0)]
		KeyBinding this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000EF6 RID: 3830
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Add([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);

		// Token: 0x06000EF7 RID: 3831
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x06000EF8 RID: 3832
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Key([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);
	}
}
