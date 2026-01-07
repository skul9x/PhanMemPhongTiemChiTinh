using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002EC RID: 748
	[InterfaceType(2)]
	[Guid("0002446B-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface AllowEditRange
	{
		// Token: 0x17001F37 RID: 7991
		// (get) Token: 0x06003DFC RID: 15868
		// (set) Token: 0x06003DFD RID: 15869
		[DispId(199)]
		string Title { [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001F38 RID: 7992
		// (get) Token: 0x06003DFE RID: 15870
		// (set) Token: 0x06003DFF RID: 15871
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06003E00 RID: 15872
		[DispId(2237)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ChangePassword([MarshalAs(UnmanagedType.BStr)] [In] string Password);

		// Token: 0x06003E01 RID: 15873
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003E02 RID: 15874
		[DispId(285)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17001F39 RID: 7993
		// (get) Token: 0x06003E03 RID: 15875
		[DispId(2238)]
		UserAccessList Users { [DispId(2238)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
