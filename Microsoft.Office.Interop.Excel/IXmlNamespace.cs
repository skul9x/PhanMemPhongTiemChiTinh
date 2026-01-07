using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E1 RID: 481
	[Guid("00024476-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IXmlNamespace
	{
		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060020F0 RID: 8432
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060020F1 RID: 8433
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060020F2 RID: 8434
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060020F3 RID: 8435
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060020F4 RID: 8436
		[DispId(2325)]
		string Uri { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060020F5 RID: 8437
		[DispId(2326)]
		string Prefix { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
