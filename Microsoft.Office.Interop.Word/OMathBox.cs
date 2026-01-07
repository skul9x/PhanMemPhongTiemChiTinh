using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028B RID: 651
	[TypeLibType(4288)]
	[Guid("842C37FE-C76F-4B2B-9B60-C408CB5E838E")]
	[ComImport]
	public interface OMathBox
	{
		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06001F4E RID: 8014
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06001F4F RID: 8015
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06001F50 RID: 8016
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06001F51 RID: 8017
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06001F52 RID: 8018
		// (set) Token: 0x06001F53 RID: 8019
		[DispId(104)]
		bool OpEmu { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06001F54 RID: 8020
		// (set) Token: 0x06001F55 RID: 8021
		[DispId(105)]
		bool NoBreak { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06001F56 RID: 8022
		// (set) Token: 0x06001F57 RID: 8023
		[DispId(106)]
		bool Diff { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
