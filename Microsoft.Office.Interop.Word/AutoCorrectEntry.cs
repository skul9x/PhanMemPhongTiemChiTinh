using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F0 RID: 240
	[Guid("00020947-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCorrectEntry
	{
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060008AE RID: 2222
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060008AF RID: 2223
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060008B0 RID: 2224
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060008B1 RID: 2225
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060008B2 RID: 2226
		// (set) Token: 0x060008B3 RID: 2227
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060008B4 RID: 2228
		// (set) Token: 0x060008B5 RID: 2229
		[DispId(3)]
		string Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060008B6 RID: 2230
		[DispId(4)]
		bool RichText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060008B7 RID: 2231
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060008B8 RID: 2232
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
