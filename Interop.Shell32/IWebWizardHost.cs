using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000031 RID: 49
	[DefaultMember("FinalBack")]
	[Guid("18BCC359-4990-4BFB-B951-3C83702BE5F9")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IWebWizardHost
	{
		// Token: 0x060001FA RID: 506
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FinalBack();

		// Token: 0x060001FB RID: 507
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FinalNext();

		// Token: 0x060001FC RID: 508
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cancel();

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001FE RID: 510
		// (set) Token: 0x060001FD RID: 509
		[DispId(3)]
		string Caption { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000200 RID: 512
		// (set) Token: 0x060001FF RID: 511
		[DispId(4)]
		object Property { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000201 RID: 513
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWizardButtons([In] bool vfEnableBack, [In] bool vfEnableNext, [In] bool vfLastPage);

		// Token: 0x06000202 RID: 514
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetHeaderText([MarshalAs(UnmanagedType.BStr)] [In] string bstrHeaderTitle, [MarshalAs(UnmanagedType.BStr)] [In] string bstrHeaderSubtitle);
	}
}
