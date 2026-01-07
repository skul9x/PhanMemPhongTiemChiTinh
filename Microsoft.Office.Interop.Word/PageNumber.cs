using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013D RID: 317
	[Guid("00020987-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PageNumber
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000E5C RID: 3676
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000E5D RID: 3677
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000E5E RID: 3678
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000E5F RID: 3679
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000E60 RID: 3680
		// (set) Token: 0x06000E61 RID: 3681
		[DispId(3)]
		WdPageNumberAlignment Alignment { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000E62 RID: 3682
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06000E63 RID: 3683
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06000E64 RID: 3684
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06000E65 RID: 3685
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
