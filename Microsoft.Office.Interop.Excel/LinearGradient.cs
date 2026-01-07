using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200032F RID: 815
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000244AF-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LinearGradient
	{
		// Token: 0x1700214B RID: 8523
		// (get) Token: 0x06004115 RID: 16661
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700214C RID: 8524
		// (get) Token: 0x06004116 RID: 16662
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700214D RID: 8525
		// (get) Token: 0x06004117 RID: 16663
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700214E RID: 8526
		// (get) Token: 0x06004118 RID: 16664
		[DispId(2761)]
		ColorStops ColorStops { [DispId(2761)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700214F RID: 8527
		// (get) Token: 0x06004119 RID: 16665
		// (set) Token: 0x0600411A RID: 16666
		[DispId(1623)]
		double Degree { [DispId(1623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
