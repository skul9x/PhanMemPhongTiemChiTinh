using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D6 RID: 470
	[Guid("0002446B-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAllowEditRange
	{
		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x0600206B RID: 8299
		// (set) Token: 0x0600206C RID: 8300
		[DispId(199)]
		string Title { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x0600206D RID: 8301
		// (set) Token: 0x0600206E RID: 8302
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x0600206F RID: 8303
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangePassword([MarshalAs(UnmanagedType.BStr)] [In] string Password);

		// Token: 0x06002070 RID: 8304
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002071 RID: 8305
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06002072 RID: 8306
		[DispId(2238)]
		UserAccessList Users { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
