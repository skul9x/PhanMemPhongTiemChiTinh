using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000229 RID: 553
	[Guid("000209E1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OtherCorrectionsException
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06001C50 RID: 7248
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06001C51 RID: 7249
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06001C52 RID: 7250
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06001C53 RID: 7251
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06001C54 RID: 7252
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C55 RID: 7253
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
