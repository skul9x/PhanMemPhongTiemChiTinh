using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002EE RID: 750
	[InterfaceType(2)]
	[Guid("0002446D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface UserAccess
	{
		// Token: 0x17001F3D RID: 7997
		// (get) Token: 0x06003E0A RID: 15882
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F3E RID: 7998
		// (get) Token: 0x06003E0B RID: 15883
		// (set) Token: 0x06003E0C RID: 15884
		[DispId(2020)]
		bool AllowEdit { [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2020)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003E0D RID: 15885
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}
