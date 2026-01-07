using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E4 RID: 484
	[Guid("00024479-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IXmlSchema
	{
		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06002107 RID: 8455
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06002108 RID: 8456
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06002109 RID: 8457
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x0600210A RID: 8458
		[DispId(2332)]
		XmlNamespace Namespace { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x0600210B RID: 8459
		[DispId(2333)]
		string XML { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x0600210C RID: 8460
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
