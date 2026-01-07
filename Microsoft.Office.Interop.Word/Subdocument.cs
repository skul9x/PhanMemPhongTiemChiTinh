using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013F RID: 319
	[Guid("00020989-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Subdocument
	{
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000E73 RID: 3699
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000E74 RID: 3700
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000E75 RID: 3701
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000E76 RID: 3702
		// (set) Token: 0x06000E77 RID: 3703
		[DispId(1)]
		bool Locked { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000E78 RID: 3704
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000E79 RID: 3705
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000E7A RID: 3706
		[DispId(4)]
		string Path { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000E7B RID: 3707
		[DispId(5)]
		bool HasFile { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06000E7C RID: 3708
		[DispId(6)]
		int Level { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E7D RID: 3709
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000E7E RID: 3710
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Split([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000E7F RID: 3711
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();
	}
}
