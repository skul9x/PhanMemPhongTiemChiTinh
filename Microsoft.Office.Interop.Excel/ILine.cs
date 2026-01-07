using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200014D RID: 333
	[Guid("0002089A-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ILine
	{
		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600120A RID: 4618
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600120B RID: 4619
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600120C RID: 4620
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x0600120D RID: 4621
		[DispId(615)]
		Range BottomRightCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600120E RID: 4622
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x0600120F RID: 4623
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06001210 RID: 4624
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06001211 RID: 4625
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06001212 RID: 4626
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06001213 RID: 4627
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001214 RID: 4628
		// (set) Token: 0x06001215 RID: 4629
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001216 RID: 4630
		// (set) Token: 0x06001217 RID: 4631
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001218 RID: 4632
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001219 RID: 4633
		// (set) Token: 0x0600121A RID: 4634
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x0600121B RID: 4635
		// (set) Token: 0x0600121C RID: 4636
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x0600121D RID: 4637
		// (set) Token: 0x0600121E RID: 4638
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x0600121F RID: 4639
		// (set) Token: 0x06001220 RID: 4640
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001221 RID: 4641
		// (set) Token: 0x06001222 RID: 4642
		[DispId(617)]
		object Placement { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001223 RID: 4643
		// (set) Token: 0x06001224 RID: 4644
		[DispId(618)]
		bool PrintObject { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001225 RID: 4645
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001226 RID: 4646
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001227 RID: 4647
		// (set) Token: 0x06001228 RID: 4648
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001229 RID: 4649
		[DispId(620)]
		Range TopLeftCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600122A RID: 4650
		// (set) Token: 0x0600122B RID: 4651
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x0600122C RID: 4652
		// (set) Token: 0x0600122D RID: 4653
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600122E RID: 4654
		[DispId(622)]
		int ZOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x0600122F RID: 4655
		[DispId(1528)]
		ShapeRange ShapeRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001230 RID: 4656
		// (set) Token: 0x06001231 RID: 4657
		[DispId(611)]
		object ArrowHeadLength { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001232 RID: 4658
		// (set) Token: 0x06001233 RID: 4659
		[DispId(612)]
		object ArrowHeadStyle { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001234 RID: 4660
		// (set) Token: 0x06001235 RID: 4661
		[DispId(613)]
		object ArrowHeadWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001236 RID: 4662
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
