using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DE RID: 478
	[TypeLibType(4112)]
	[Guid("00024473-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IListColumn
	{
		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x060020D0 RID: 8400
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x060020D1 RID: 8401
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x060020D2 RID: 8402
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060020D3 RID: 8403
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x060020D4 RID: 8404
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x060020D5 RID: 8405
		[DispId(2321)]
		ListDataFormat ListDataFormat { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x060020D6 RID: 8406
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x060020D7 RID: 8407
		// (set) Token: 0x060020D8 RID: 8408
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x060020D9 RID: 8409
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x060020DA RID: 8410
		// (set) Token: 0x060020DB RID: 8411
		[DispId(2322)]
		XlTotalsCalculation TotalsCalculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x060020DC RID: 8412
		[DispId(2258)]
		XPath XPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x060020DD RID: 8413
		[DispId(2323)]
		string SharePointFormula { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060020DE RID: 8414
		[DispId(705)]
		Range DataBodyRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060020DF RID: 8415
		[DispId(2681)]
		Range Total { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
