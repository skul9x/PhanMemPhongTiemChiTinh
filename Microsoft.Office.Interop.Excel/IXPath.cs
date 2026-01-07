using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E9 RID: 489
	[TypeLibType(4112)]
	[Guid("0002447E-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IXPath
	{
		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06002149 RID: 8521
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600214A RID: 8522
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600214B RID: 8523
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600214C RID: 8524
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600214D RID: 8525
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x0600214E RID: 8526
		[DispId(2262)]
		XmlMap Map { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600214F RID: 8527
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetValue([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Repeating);

		// Token: 0x06002150 RID: 8528
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06002151 RID: 8529
		[DispId(2360)]
		bool Repeating { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
