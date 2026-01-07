using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015B RID: 347
	[DefaultMember("Percentage")]
	[Guid("000209A6-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Zoom
	{
		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001140 RID: 4416
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001141 RID: 4417
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001142 RID: 4418
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001143 RID: 4419
		// (set) Token: 0x06001144 RID: 4420
		[DispId(0)]
		[IndexerName("Percentage")]
		int Percentage { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001145 RID: 4421
		// (set) Token: 0x06001146 RID: 4422
		[DispId(1)]
		WdPageFit PageFit { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001147 RID: 4423
		// (set) Token: 0x06001148 RID: 4424
		[DispId(2)]
		int PageRows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001149 RID: 4425
		// (set) Token: 0x0600114A RID: 4426
		[DispId(3)]
		int PageColumns { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
