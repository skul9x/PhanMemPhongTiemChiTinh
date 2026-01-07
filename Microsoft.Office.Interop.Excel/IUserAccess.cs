using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D8 RID: 472
	[TypeLibType(4112)]
	[Guid("0002446D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IUserAccess
	{
		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06002079 RID: 8313
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x0600207A RID: 8314
		// (set) Token: 0x0600207B RID: 8315
		[DispId(2020)]
		bool AllowEdit { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600207C RID: 8316
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
