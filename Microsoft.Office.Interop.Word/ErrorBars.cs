using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F6 RID: 758
	[Guid("194F8476-B79D-4572-A609-294207DE77C1")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ErrorBars
	{
		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x0600230F RID: 8975
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06002310 RID: 8976
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002311 RID: 8977
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06002312 RID: 8978
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002313 RID: 8979
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002314 RID: 8980
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06002315 RID: 8981
		// (set) Token: 0x06002316 RID: 8982
		[DispId(1124)]
		XlEndStyleCap EndStyle { [DispId(1124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06002317 RID: 8983
		[DispId(1610743816)]
		ChartFormat Format { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06002318 RID: 8984
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06002319 RID: 8985
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
