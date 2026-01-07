using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028A RID: 650
	[Guid("F08B45F1-8F23-4156-9D63-1820C0ED229A")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathBar
	{
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06001F48 RID: 8008
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06001F49 RID: 8009
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06001F4A RID: 8010
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06001F4B RID: 8011
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06001F4C RID: 8012
		// (set) Token: 0x06001F4D RID: 8013
		[DispId(104)]
		bool BarTop { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
