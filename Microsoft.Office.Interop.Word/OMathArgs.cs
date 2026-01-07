using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000287 RID: 647
	[DefaultMember("Item")]
	[Guid("8245795B-9AED-4943-A16D-E586ED8180D1")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathArgs
	{
		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06001F21 RID: 7969
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06001F22 RID: 7970
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06001F23 RID: 7971
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06001F24 RID: 7972
		[DispId(103)]
		int Count { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001F25 RID: 7973
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMath Item([In] int Index);

		// Token: 0x06001F26 RID: 7974
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMath Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object BeforeArg);
	}
}
