using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200024D RID: 589
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002087B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SoundNote
	{
		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06002A3E RID: 10814
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06002A3F RID: 10815
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06002A40 RID: 10816
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002A41 RID: 10817
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002A42 RID: 10818
		[DispId(917)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Import([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06002A43 RID: 10819
		[DispId(918)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Play();

		// Token: 0x06002A44 RID: 10820
		[DispId(919)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Record();
	}
}
