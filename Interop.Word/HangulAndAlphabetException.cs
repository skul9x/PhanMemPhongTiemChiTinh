using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016E RID: 366
	[Guid("000209D2-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HangulAndAlphabetException
	{
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060010C0 RID: 4288
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060010C1 RID: 4289
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060010C2 RID: 4290
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060010C3 RID: 4291
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060010C4 RID: 4292
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060010C5 RID: 4293
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
