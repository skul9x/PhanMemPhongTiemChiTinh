using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200000F RID: 15
	[Guid("08EC3E00-50B0-11CF-960C-0080C7F4EE85")]
	[DefaultMember("Name")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FolderItemVerb
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003F RID: 63
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000040 RID: 64
		[DispId(1610743809)]
		object Parent { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000041 RID: 65
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000042 RID: 66
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoIt();
	}
}
