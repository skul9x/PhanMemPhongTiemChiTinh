using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F2 RID: 242
	[Guid("00020945-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FirstLetterException
	{
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000743 RID: 1859
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000744 RID: 1860
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000745 RID: 1861
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000746 RID: 1862
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000747 RID: 1863
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000748 RID: 1864
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
