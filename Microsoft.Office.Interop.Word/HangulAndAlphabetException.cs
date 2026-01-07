using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016E RID: 366
	[Guid("000209D2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HangulAndAlphabetException
	{
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x060013FB RID: 5115
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x060013FC RID: 5116
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x060013FD RID: 5117
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x060013FE RID: 5118
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060013FF RID: 5119
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001400 RID: 5120
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
