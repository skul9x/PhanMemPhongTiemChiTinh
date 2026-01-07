using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001EE RID: 494
	[TypeLibType(4304)]
	[Guid("000209F7-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents
	{
		// Token: 0x06001B65 RID: 7013
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001B66 RID: 7014
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001B67 RID: 7015
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();
	}
}
