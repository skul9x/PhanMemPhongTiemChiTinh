using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000288 RID: 648
	[TypeLibType(4096)]
	[Guid("00024423-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface CustomView
	{
		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x06003637 RID: 13879
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x06003638 RID: 13880
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x06003639 RID: 13881
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x0600363A RID: 13882
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x0600363B RID: 13883
		[DispId(1577)]
		bool PrintSettings { [DispId(1577)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x0600363C RID: 13884
		[DispId(1578)]
		bool RowColSettings { [DispId(1578)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600363D RID: 13885
		[DispId(496)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Show();

		// Token: 0x0600363E RID: 13886
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}
