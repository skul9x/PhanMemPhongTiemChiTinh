using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200033A RID: 826
	[Guid("9E6B5EC5-E8E4-40AF-9540-6203F71E2823")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CoAuthUpdate
	{
		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06002588 RID: 9608
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x06002589 RID: 9609
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x0600258A RID: 9610
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x0600258B RID: 9611
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
