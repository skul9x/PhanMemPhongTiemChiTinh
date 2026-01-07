using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F9 RID: 249
	[TypeLibType(4288)]
	[Guid("0002093E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Endnote
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000911 RID: 2321
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000912 RID: 2322
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000913 RID: 2323
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000914 RID: 2324
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000915 RID: 2325
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000916 RID: 2326
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000917 RID: 2327
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
