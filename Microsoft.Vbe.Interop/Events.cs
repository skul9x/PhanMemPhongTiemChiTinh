using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000F RID: 15
	[Guid("0002E167-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface Events
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000049 RID: 73
		[DispId(202)]
		ReferencesEvents ReferencesEvents { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600004A RID: 74
		[DispId(205)]
		CommandBarEvents CommandBarEvents { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
