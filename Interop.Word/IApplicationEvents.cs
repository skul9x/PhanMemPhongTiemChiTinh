using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001A3 RID: 419
	[TypeLibType(4304)]
	[Guid("000209F7-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents
	{
		// Token: 0x0600151A RID: 5402
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x0600151B RID: 5403
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x0600151C RID: 5404
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();
	}
}
