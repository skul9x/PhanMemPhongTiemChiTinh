using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002DF RID: 735
	[DefaultMember("_Default")]
	[Guid("0002445E-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface SmartTagAction
	{
		// Token: 0x17001ED9 RID: 7897
		// (get) Token: 0x06003D78 RID: 15736
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001EDA RID: 7898
		// (get) Token: 0x06003D79 RID: 15737
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EDB RID: 7899
		// (get) Token: 0x06003D7A RID: 15738
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001EDC RID: 7900
		// (get) Token: 0x06003D7B RID: 15739
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003D7C RID: 15740
		[DispId(2211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17001EDD RID: 7901
		// (get) Token: 0x06003D7D RID: 15741
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001EDE RID: 7902
		// (get) Token: 0x06003D7E RID: 15742
		[DispId(108)]
		XlSmartTagControlType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EDF RID: 7903
		// (get) Token: 0x06003D7F RID: 15743
		[DispId(2297)]
		bool PresentInPane { [DispId(2297)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001EE0 RID: 7904
		// (get) Token: 0x06003D80 RID: 15744
		// (set) Token: 0x06003D81 RID: 15745
		[DispId(2298)]
		bool ExpandHelp { [DispId(2298)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2298)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EE1 RID: 7905
		// (get) Token: 0x06003D82 RID: 15746
		// (set) Token: 0x06003D83 RID: 15747
		[DispId(2299)]
		bool CheckboxState { [DispId(2299)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2299)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EE2 RID: 7906
		// (get) Token: 0x06003D84 RID: 15748
		// (set) Token: 0x06003D85 RID: 15749
		[DispId(2300)]
		string TextboxText { [DispId(2300)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2300)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001EE3 RID: 7907
		// (get) Token: 0x06003D86 RID: 15750
		// (set) Token: 0x06003D87 RID: 15751
		[DispId(2301)]
		int ListSelection { [DispId(2301)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2301)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EE4 RID: 7908
		// (get) Token: 0x06003D88 RID: 15752
		// (set) Token: 0x06003D89 RID: 15753
		[DispId(2302)]
		int RadioGroupSelection { [DispId(2302)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2302)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001EE5 RID: 7909
		// (get) Token: 0x06003D8A RID: 15754
		[DispId(2303)]
		object ActiveXControl { [DispId(2303)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
