using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200033C RID: 828
	[Guid("E59544D5-C299-46A0-84C1-C51AB38F9759")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface CoAuthor
	{
		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06002592 RID: 9618
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06002593 RID: 9619
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06002594 RID: 9620
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06002595 RID: 9621
		[DispId(1)]
		string ID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06002596 RID: 9622
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06002597 RID: 9623
		[DispId(3)]
		bool IsMe { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x06002598 RID: 9624
		[DispId(4)]
		CoAuthLocks Locks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x06002599 RID: 9625
		[DispId(5)]
		string EmailAddress { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
