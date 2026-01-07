using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000275 RID: 629
	[Guid("DD947D72-F33C-4198-9BDF-F86181D05E41")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Editor
	{
		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06001E82 RID: 7810
		[DispId(100)]
		string ID { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06001E83 RID: 7811
		[DispId(101)]
		string Name { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06001E84 RID: 7812
		[DispId(102)]
		Range Range { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06001E85 RID: 7813
		[DispId(103)]
		Range NextRange { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06001E86 RID: 7814
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06001E87 RID: 7815
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06001E88 RID: 7816
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E89 RID: 7817
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E8A RID: 7818
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x06001E8B RID: 7819
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
