using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F2 RID: 498
	[TypeLibType(4112)]
	[Guid("00024487-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWorksheetView
	{
		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x0600219B RID: 8603
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x0600219C RID: 8604
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x0600219D RID: 8605
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x0600219E RID: 8606
		[DispId(751)]
		object Sheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x0600219F RID: 8607
		// (set) Token: 0x060021A0 RID: 8608
		[DispId(645)]
		bool DisplayGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060021A1 RID: 8609
		// (set) Token: 0x060021A2 RID: 8610
		[DispId(644)]
		bool DisplayFormulas { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060021A3 RID: 8611
		// (set) Token: 0x060021A4 RID: 8612
		[DispId(646)]
		bool DisplayHeadings { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060021A5 RID: 8613
		// (set) Token: 0x060021A6 RID: 8614
		[DispId(647)]
		bool DisplayOutline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060021A7 RID: 8615
		// (set) Token: 0x060021A8 RID: 8616
		[DispId(649)]
		bool DisplayZeros { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
