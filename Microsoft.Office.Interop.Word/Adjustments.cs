using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016F RID: 367
	[Guid("000209C4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Adjustments
	{
		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001401 RID: 5121
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001402 RID: 5122
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001403 RID: 5123
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001404 RID: 5124
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AEA RID: 2794
		[DispId(0)]
		float this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: In]
			set;
		}
	}
}
