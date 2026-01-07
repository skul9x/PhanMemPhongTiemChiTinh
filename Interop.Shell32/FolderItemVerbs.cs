using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x0200000E RID: 14
	[Guid("1F8352C0-50B0-11CF-960C-0080C7F4EE85")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FolderItemVerbs : IEnumerable
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003A RID: 58
		[DispId(1610743808)]
		int Count { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003B RID: 59
		[DispId(1610743809)]
		object Application { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003C RID: 60
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600003D RID: 61
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FolderItemVerb Item([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object index);

		// Token: 0x0600003E RID: 62
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
