using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000232 RID: 562
	[TypeLibType(4288)]
	[Guid("B923FDE0-F08C-11D3-91B0-00105A0A19FD")]
	[DefaultMember("Value")]
	[ComImport]
	public interface CustomProperty
	{
		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06001CAD RID: 7341
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06001CAE RID: 7342
		// (set) Token: 0x06001CAF RID: 7343
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06001CB0 RID: 7344
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06001CB1 RID: 7345
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06001CB2 RID: 7346
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001CB3 RID: 7347
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
