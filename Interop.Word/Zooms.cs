using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200015C RID: 348
	[TypeLibType(4288)]
	[Guid("000209A7-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface Zooms
	{
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06000EB2 RID: 3762
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06000EB3 RID: 3763
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000EB4 RID: 3764
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000EB5 RID: 3765
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Zoom Item([In] WdViewType Index);
	}
}
