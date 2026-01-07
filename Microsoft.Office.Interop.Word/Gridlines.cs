using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002EA RID: 746
	[TypeLibType(4288)]
	[Guid("FC9090AF-0DDB-4EC1-86E8-8751F2199F2C")]
	[ComImport]
	public interface Gridlines
	{
		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06002203 RID: 8707
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002204 RID: 8708
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06002205 RID: 8709
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06002206 RID: 8710
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002207 RID: 8711
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06002208 RID: 8712
		[DispId(1610743813)]
		ChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06002209 RID: 8713
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x0600220A RID: 8714
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
