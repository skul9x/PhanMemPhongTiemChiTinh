using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200030F RID: 783
	[InterfaceType(2)]
	[Guid("0002448F-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Action
	{
		// Token: 0x1700205F RID: 8287
		// (get) Token: 0x06003FAD RID: 16301
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002060 RID: 8288
		// (get) Token: 0x06003FAE RID: 16302
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002061 RID: 8289
		// (get) Token: 0x06003FAF RID: 16303
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002062 RID: 8290
		// (get) Token: 0x06003FB0 RID: 16304
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002063 RID: 8291
		// (get) Token: 0x06003FB1 RID: 16305
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002064 RID: 8292
		// (get) Token: 0x06003FB2 RID: 16306
		[DispId(108)]
		XlActionType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002065 RID: 8293
		// (get) Token: 0x06003FB3 RID: 16307
		[DispId(2712)]
		string Coordinate { [DispId(2712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002066 RID: 8294
		// (get) Token: 0x06003FB4 RID: 16308
		[DispId(2713)]
		string Content { [DispId(2713)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003FB5 RID: 16309
		[DispId(2211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Execute();
	}
}
