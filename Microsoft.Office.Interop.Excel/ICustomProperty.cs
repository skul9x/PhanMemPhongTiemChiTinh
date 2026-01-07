using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001BE RID: 446
	[DefaultMember("_Default")]
	[Guid("00024453-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ICustomProperty
	{
		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06001F68 RID: 8040
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06001F69 RID: 8041
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06001F6A RID: 8042
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06001F6B RID: 8043
		// (set) Token: 0x06001F6C RID: 8044
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06001F6D RID: 8045
		// (set) Token: 0x06001F6E RID: 8046
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06001F6F RID: 8047
		[DispId(0)]
		[IndexerName("_Default")]
		object _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06001F70 RID: 8048
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
