using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002EF RID: 751
	[InterfaceType(2)]
	[Guid("0002446E-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RTD
	{
		// Token: 0x17001F3F RID: 7999
		// (get) Token: 0x06003E0E RID: 15886
		// (set) Token: 0x06003E0F RID: 15887
		[DispId(2240)]
		int ThrottleInterval { [DispId(2240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2240)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003E10 RID: 15888
		[DispId(2241)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RefreshData();

		// Token: 0x06003E11 RID: 15889
		[DispId(2242)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RestartServers();
	}
}
