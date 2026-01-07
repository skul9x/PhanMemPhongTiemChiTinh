using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000124 RID: 292
	[Guid("0002441E-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotFormula
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000A6B RID: 2667
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000A6C RID: 2668
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000A6D RID: 2669
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000A6E RID: 2670
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000A6F RID: 2671
		// (set) Token: 0x06000A70 RID: 2672
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000A71 RID: 2673
		// (set) Token: 0x06000A72 RID: 2674
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000A73 RID: 2675
		// (set) Token: 0x06000A74 RID: 2676
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000A75 RID: 2677
		// (set) Token: 0x06000A76 RID: 2678
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000A77 RID: 2679
		// (set) Token: 0x06000A78 RID: 2680
		[DispId(2084)]
		string StandardFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
