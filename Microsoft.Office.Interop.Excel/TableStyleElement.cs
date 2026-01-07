using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000325 RID: 805
	[TypeLibType(4096)]
	[Guid("000244A5-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface TableStyleElement
	{
		// Token: 0x17002107 RID: 8455
		// (get) Token: 0x060040A9 RID: 16553
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002108 RID: 8456
		// (get) Token: 0x060040AA RID: 16554
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002109 RID: 8457
		// (get) Token: 0x060040AB RID: 16555
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700210A RID: 8458
		// (get) Token: 0x060040AC RID: 16556
		[DispId(2735)]
		bool HasFormat { [DispId(2735)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700210B RID: 8459
		// (get) Token: 0x060040AD RID: 16557
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700210C RID: 8460
		// (get) Token: 0x060040AE RID: 16558
		[DispId(435)]
		Borders Borders { [DispId(435)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700210D RID: 8461
		// (get) Token: 0x060040AF RID: 16559
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700210E RID: 8462
		// (get) Token: 0x060040B0 RID: 16560
		// (set) Token: 0x060040B1 RID: 16561
		[DispId(2736)]
		int StripeSize { [DispId(2736)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2736)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060040B2 RID: 16562
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Clear();
	}
}
