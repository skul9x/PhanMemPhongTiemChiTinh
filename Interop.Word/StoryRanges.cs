using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000142 RID: 322
	[DefaultMember("Item")]
	[Guid("0002098C-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface StoryRanges : IEnumerable
	{
		// Token: 0x06000C97 RID: 3223
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000C98 RID: 3224
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000C99 RID: 3225
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000C9A RID: 3226
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000C9B RID: 3227
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C9C RID: 3228
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Item([In] WdStoryType Index);
	}
}
