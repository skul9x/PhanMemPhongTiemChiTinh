using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C0 RID: 448
	[Guid("00024455-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ICalculatedMember
	{
		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06001F79 RID: 8057
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06001F7A RID: 8058
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06001F7B RID: 8059
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06001F7C RID: 8060
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06001F7D RID: 8061
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06001F7E RID: 8062
		[DispId(721)]
		string SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06001F7F RID: 8063
		[DispId(2187)]
		int SolveOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06001F80 RID: 8064
		[DispId(2188)]
		bool IsValid { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06001F81 RID: 8065
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001F82 RID: 8066
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06001F83 RID: 8067
		[DispId(108)]
		XlCalculatedMemberType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
