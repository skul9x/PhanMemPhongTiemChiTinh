using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000DF RID: 223
	[TypeLibType(4304)]
	[Guid("919AA22C-B9AD-11D3-8D59-0050048384E3")]
	[ComImport]
	public interface ILicValidator
	{
		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000760 RID: 1888
		[DispId(1)]
		object Products { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000761 RID: 1889
		// (set) Token: 0x06000762 RID: 1890
		[DispId(2)]
		int Selection { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
