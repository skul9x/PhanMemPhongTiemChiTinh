using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000281 RID: 641
	[TypeLibType(4288)]
	[Guid("4A6AE865-199D-4EA3-9F6B-125BD9C40EDF")]
	[ComImport]
	public interface Source
	{
		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06001EDF RID: 7903
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06001EE0 RID: 7904
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06001EE1 RID: 7905
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06001EE2 RID: 7906
		[DispId(103)]
		string Tag { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06001EE3 RID: 7907
		// (set) Token: 0x06001EE4 RID: 7908
		[DispId(104)]
		string Field { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06001EE5 RID: 7909
		[DispId(105)]
		string XML { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06001EE6 RID: 7910
		[DispId(107)]
		bool Cited { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001EE7 RID: 7911
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
