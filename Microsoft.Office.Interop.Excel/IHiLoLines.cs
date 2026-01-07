using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000196 RID: 406
	[TypeLibType(4112)]
	[Guid("000208C2-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IHiLoLines
	{
		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06001C1A RID: 7194
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06001C1B RID: 7195
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06001C1C RID: 7196
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06001C1D RID: 7197
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C1E RID: 7198
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06001C1F RID: 7199
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C20 RID: 7200
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06001C21 RID: 7201
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
