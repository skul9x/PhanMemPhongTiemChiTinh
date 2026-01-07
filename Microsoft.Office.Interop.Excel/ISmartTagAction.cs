using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C9 RID: 457
	[TypeLibType(4112)]
	[Guid("0002445E-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ISmartTagAction
	{
		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06001FE7 RID: 8167
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06001FE8 RID: 8168
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06001FE9 RID: 8169
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06001FEA RID: 8170
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001FEB RID: 8171
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06001FEC RID: 8172
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06001FED RID: 8173
		[DispId(108)]
		XlSmartTagControlType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06001FEE RID: 8174
		[DispId(2297)]
		bool PresentInPane { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06001FEF RID: 8175
		// (set) Token: 0x06001FF0 RID: 8176
		[DispId(2298)]
		bool ExpandHelp { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06001FF1 RID: 8177
		// (set) Token: 0x06001FF2 RID: 8178
		[DispId(2299)]
		bool CheckboxState { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06001FF3 RID: 8179
		// (set) Token: 0x06001FF4 RID: 8180
		[DispId(2300)]
		string TextboxText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06001FF5 RID: 8181
		// (set) Token: 0x06001FF6 RID: 8182
		[DispId(2301)]
		int ListSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06001FF7 RID: 8183
		// (set) Token: 0x06001FF8 RID: 8184
		[DispId(2302)]
		int RadioGroupSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06001FF9 RID: 8185
		[DispId(2303)]
		object ActiveXControl { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
