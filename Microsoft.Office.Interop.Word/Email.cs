using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000223 RID: 547
	[TypeLibType(4288)]
	[Guid("000209DD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Email
	{
		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06001BD8 RID: 7128
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06001BD9 RID: 7129
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06001BDA RID: 7130
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06001BDB RID: 7131
		[DispId(105)]
		EmailAuthor CurrentEmailAuthor { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
