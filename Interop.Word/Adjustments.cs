using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016F RID: 367
	[TypeLibType(4288)]
	[Guid("000209C4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Adjustments
	{
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060010C6 RID: 4294
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060010C7 RID: 4295
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060010C8 RID: 4296
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060010C9 RID: 4297
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008FF RID: 2303
		[DispId(0)]
		float this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: In]
			set;
		}
	}
}
