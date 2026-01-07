using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200020C RID: 524
	[Guid("000244A2-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPage
	{
		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x06002304 RID: 8964
		[DispId(1018)]
		HeaderFooter LeftHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x06002305 RID: 8965
		[DispId(1011)]
		HeaderFooter CenterHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06002306 RID: 8966
		[DispId(1026)]
		HeaderFooter RightHeader { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06002307 RID: 8967
		[DispId(1017)]
		HeaderFooter LeftFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x06002308 RID: 8968
		[DispId(1010)]
		HeaderFooter CenterFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x06002309 RID: 8969
		[DispId(1025)]
		HeaderFooter RightFooter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
