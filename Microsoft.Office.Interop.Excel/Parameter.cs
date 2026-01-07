using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000290 RID: 656
	[Guid("0002442A-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Parameter
	{
		// Token: 0x17001AF0 RID: 6896
		// (get) Token: 0x06003705 RID: 14085
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x06003706 RID: 14086
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x06003707 RID: 14087
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x06003708 RID: 14088
		// (set) Token: 0x06003709 RID: 14089
		[DispId(722)]
		XlParameterDataType DataType { [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(722)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x0600370A RID: 14090
		[DispId(108)]
		XlParameterType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x0600370B RID: 14091
		[DispId(1599)]
		string PromptString { [DispId(1599)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x0600370C RID: 14092
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x0600370D RID: 14093
		[DispId(1600)]
		Range SourceRange { [DispId(1600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x0600370E RID: 14094
		// (set) Token: 0x0600370F RID: 14095
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003710 RID: 14096
		[DispId(1601)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetParam([In] XlParameterType Type, [MarshalAs(UnmanagedType.Struct)] [In] object Value);

		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x06003711 RID: 14097
		// (set) Token: 0x06003712 RID: 14098
		[DispId(1879)]
		bool RefreshOnChange { [DispId(1879)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1879)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
