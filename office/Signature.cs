using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B0 RID: 176
	[TypeLibType(4288)]
	[Guid("000C0411-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Signature : _IMsoDispObj
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000666 RID: 1638
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000667 RID: 1639
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000668 RID: 1640
		[DispId(1610809344)]
		string Signer { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000669 RID: 1641
		[DispId(1610809345)]
		string Issuer { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600066A RID: 1642
		[DispId(1610809346)]
		object ExpireDate { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600066B RID: 1643
		[DispId(1610809347)]
		bool IsValid { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x0600066C RID: 1644
		// (set) Token: 0x0600066D RID: 1645
		[DispId(1610809348)]
		bool AttachCertificate { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600066E RID: 1646
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x0600066F RID: 1647
		[DispId(1610809351)]
		object Parent { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000670 RID: 1648
		[DispId(1610809352)]
		bool IsCertificateExpired { [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000671 RID: 1649
		[DispId(1610809353)]
		bool IsCertificateRevoked { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000672 RID: 1650
		[DispId(1610809354)]
		object SignDate { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
