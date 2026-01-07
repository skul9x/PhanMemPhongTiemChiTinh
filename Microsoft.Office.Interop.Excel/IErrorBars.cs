using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001A2 RID: 418
	[Guid("000208CE-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IErrorBars
	{
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001CDF RID: 7391
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001CE0 RID: 7392
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001CE1 RID: 7393
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06001CE2 RID: 7394
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001CE3 RID: 7395
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06001CE4 RID: 7396
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CE5 RID: 7397
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001CE6 RID: 7398
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06001CE7 RID: 7399
		// (set) Token: 0x06001CE8 RID: 7400
		[DispId(1124)]
		XlEndStyleCap EndStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06001CE9 RID: 7401
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
