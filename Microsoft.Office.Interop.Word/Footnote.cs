using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F8 RID: 248
	[TypeLibType(4288)]
	[Guid("0002093F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Footnote
	{
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x0600090A RID: 2314
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600090B RID: 2315
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600090C RID: 2316
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600090D RID: 2317
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x0600090E RID: 2318
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x0600090F RID: 2319
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000910 RID: 2320
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
