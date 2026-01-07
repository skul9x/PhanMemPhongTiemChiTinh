using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200000C RID: 12
	[TypeLibType(4160)]
	[Guid("4A3DF050-23BD-11D2-939F-00A0C91EEDBA")]
	[ComImport]
	public interface DFConstraint
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000027 RID: 39
		[DispId(1610743808)]
		string Name { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000028 RID: 40
		[DispId(1610743809)]
		object Value { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
