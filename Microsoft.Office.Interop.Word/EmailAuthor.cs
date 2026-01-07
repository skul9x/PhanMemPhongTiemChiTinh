using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000220 RID: 544
	[TypeLibType(4288)]
	[Guid("000209D7-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EmailAuthor
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001B82 RID: 7042
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001B83 RID: 7043
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001B84 RID: 7044
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001B85 RID: 7045
		[DispId(103)]
		Style Style { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
