using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000204 RID: 516
	[Guid("0002449A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IIcon
	{
		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06002298 RID: 8856
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06002299 RID: 8857
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x0600229A RID: 8858
		[DispId(150)]
		IconSet Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x0600229B RID: 8859
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
