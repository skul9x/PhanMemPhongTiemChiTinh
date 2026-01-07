using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E1 RID: 737
	[Guid("AE6D45E5-981E-4547-8752-674BB55420A5")]
	[TypeLibType(4304)]
	[ComImport]
	public interface Corners
	{
		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06002171 RID: 8561
		[DispId(150)]
		object Parent { [DispId(150)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06002172 RID: 8562
		[DispId(110)]
		string Name { [TypeLibFunc(64)] [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002173 RID: 8563
		[DispId(235)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06002174 RID: 8564
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06002175 RID: 8565
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
