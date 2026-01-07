using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200014C RID: 332
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("00020996-0000-0000-C000-000000000046")]
	[ComImport]
	public interface KeyBindings : IEnumerable
	{
		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000CF3 RID: 3315
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000CF4 RID: 3316
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000CF5 RID: 3317
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CF6 RID: 3318
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000CF7 RID: 3319
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000CF8 RID: 3320
		[DispId(10)]
		object Context { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000CF9 RID: 3321
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Item([In] int Index);

		// Token: 0x06000CFA RID: 3322
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Add([In] WdKeyCategory KeyCategory, [MarshalAs(UnmanagedType.BStr)] [In] string Command, [In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandParameter);

		// Token: 0x06000CFB RID: 3323
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();

		// Token: 0x06000CFC RID: 3324
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		KeyBinding Key([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);
	}
}
