using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B2 RID: 178
	[TypeLibType(4304)]
	[Guid("000672AC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMsoEnvelopeVB
	{
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000673 RID: 1651
		// (set) Token: 0x06000674 RID: 1652
		[DispId(1)]
		string Introduction { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000675 RID: 1653
		[DispId(2)]
		object Item { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000676 RID: 1654
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000677 RID: 1655
		[DispId(4)]
		object CommandBars { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
