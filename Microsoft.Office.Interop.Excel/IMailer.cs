using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016A RID: 362
	[Guid("000208D1-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMailer
	{
		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060017FA RID: 6138
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060017FB RID: 6139
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060017FC RID: 6140
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060017FD RID: 6141
		// (set) Token: 0x060017FE RID: 6142
		[DispId(983)]
		object BCCRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060017FF RID: 6143
		// (set) Token: 0x06001800 RID: 6144
		[DispId(982)]
		object CCRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001801 RID: 6145
		// (set) Token: 0x06001802 RID: 6146
		[DispId(984)]
		object Enclosures { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001803 RID: 6147
		[DispId(986)]
		bool Received { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001804 RID: 6148
		[DispId(987)]
		DateTime SendDateTime { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001805 RID: 6149
		[DispId(988)]
		string Sender { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001806 RID: 6150
		// (set) Token: 0x06001807 RID: 6151
		[DispId(953)]
		string Subject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001808 RID: 6152
		// (set) Token: 0x06001809 RID: 6153
		[DispId(981)]
		object ToRecipients { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x0600180A RID: 6154
		// (set) Token: 0x0600180B RID: 6155
		[DispId(974)]
		object WhichAddress { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
