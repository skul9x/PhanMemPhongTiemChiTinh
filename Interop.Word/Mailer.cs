using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016B RID: 363
	[Guid("000209BD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Mailer
	{
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001098 RID: 4248
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001099 RID: 4249
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600109A RID: 4250
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600109B RID: 4251
		// (set) Token: 0x0600109C RID: 4252
		[DispId(100)]
		object BCCRecipients { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600109D RID: 4253
		// (set) Token: 0x0600109E RID: 4254
		[DispId(101)]
		object CCRecipients { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600109F RID: 4255
		// (set) Token: 0x060010A0 RID: 4256
		[DispId(102)]
		object Recipients { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060010A1 RID: 4257
		// (set) Token: 0x060010A2 RID: 4258
		[DispId(103)]
		object Enclosures { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060010A3 RID: 4259
		[DispId(104)]
		string Sender { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060010A4 RID: 4260
		[DispId(105)]
		DateTime SendDateTime { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060010A5 RID: 4261
		[DispId(106)]
		bool Received { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060010A6 RID: 4262
		// (set) Token: 0x060010A7 RID: 4263
		[DispId(107)]
		string Subject { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
