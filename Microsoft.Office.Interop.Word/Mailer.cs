using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016B RID: 363
	[Guid("000209BD-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Mailer
	{
		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060013D3 RID: 5075
		[DispId(1000)]
		Application Application { [DispId(1000)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060013D4 RID: 5076
		[DispId(1001)]
		int Creator { [TypeLibFunc(64)] [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x060013D5 RID: 5077
		[DispId(1002)]
		object Parent { [TypeLibFunc(64)] [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x060013D6 RID: 5078
		// (set) Token: 0x060013D7 RID: 5079
		[DispId(100)]
		object BCCRecipients { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x060013D8 RID: 5080
		// (set) Token: 0x060013D9 RID: 5081
		[DispId(101)]
		object CCRecipients { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x060013DA RID: 5082
		// (set) Token: 0x060013DB RID: 5083
		[DispId(102)]
		object Recipients { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x060013DC RID: 5084
		// (set) Token: 0x060013DD RID: 5085
		[DispId(103)]
		object Enclosures { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x060013DE RID: 5086
		[DispId(104)]
		string Sender { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x060013DF RID: 5087
		[DispId(105)]
		DateTime SendDateTime { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x060013E0 RID: 5088
		[DispId(106)]
		bool Received { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x060013E1 RID: 5089
		// (set) Token: 0x060013E2 RID: 5090
		[DispId(107)]
		string Subject { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
