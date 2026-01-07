using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000286 RID: 646
	[Guid("000208D1-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Mailer
	{
		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x0600361D RID: 13853
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x0600361E RID: 13854
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x0600361F RID: 13855
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x06003620 RID: 13856
		// (set) Token: 0x06003621 RID: 13857
		[DispId(983)]
		object BCCRecipients { [DispId(983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x06003622 RID: 13858
		// (set) Token: 0x06003623 RID: 13859
		[DispId(982)]
		object CCRecipients { [DispId(982)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(982)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x06003624 RID: 13860
		// (set) Token: 0x06003625 RID: 13861
		[DispId(984)]
		object Enclosures { [DispId(984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x06003626 RID: 13862
		[DispId(986)]
		bool Received { [DispId(986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x06003627 RID: 13863
		[DispId(987)]
		DateTime SendDateTime { [DispId(987)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x06003628 RID: 13864
		[DispId(988)]
		string Sender { [DispId(988)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x06003629 RID: 13865
		// (set) Token: 0x0600362A RID: 13866
		[DispId(953)]
		string Subject { [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(953)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x0600362B RID: 13867
		// (set) Token: 0x0600362C RID: 13868
		[DispId(981)]
		object ToRecipients { [DispId(981)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(981)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x0600362D RID: 13869
		// (set) Token: 0x0600362E RID: 13870
		[DispId(974)]
		object WhichAddress { [DispId(974)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(974)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
