using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200011C RID: 284
	[TypeLibType(4288)]
	[DefaultMember("Value")]
	[Guid("00020919-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMergeDataField
	{
		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000B7F RID: 2943
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000B80 RID: 2944
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000B81 RID: 2945
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000B82 RID: 2946
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000B83 RID: 2947
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000B84 RID: 2948
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
