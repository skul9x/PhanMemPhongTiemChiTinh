using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000340 RID: 832
	[TypeLibType(4288)]
	[Guid("6215E4B1-545A-406E-9824-0A5B5AC8AD21")]
	[ComImport]
	public interface Conflict
	{
		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x060025B3 RID: 9651
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x060025B4 RID: 9652
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x060025B5 RID: 9653
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x060025B6 RID: 9654
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x060025B7 RID: 9655
		[DispId(4)]
		WdRevisionType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x060025B8 RID: 9656
		[DispId(5)]
		int Index { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060025B9 RID: 9657
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Accept();

		// Token: 0x060025BA RID: 9658
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reject();
	}
}
