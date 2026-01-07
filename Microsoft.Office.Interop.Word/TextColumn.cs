using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012A RID: 298
	[Guid("00020974-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TextColumn
	{
		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06000CBB RID: 3259
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000CBC RID: 3260
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000CBD RID: 3261
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000CBE RID: 3262
		// (set) Token: 0x06000CBF RID: 3263
		[DispId(100)]
		float Width { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000CC0 RID: 3264
		// (set) Token: 0x06000CC1 RID: 3265
		[DispId(101)]
		float SpaceAfter { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
