using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015C RID: 348
	[DefaultMember("Item")]
	[Guid("000209A7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Zooms
	{
		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x0600114B RID: 4427
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600114C RID: 4428
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600114D RID: 4429
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600114E RID: 4430
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Zoom Item([In] WdViewType Index);
	}
}
