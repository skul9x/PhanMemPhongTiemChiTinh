using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000174 RID: 372
	[TypeLibType(4112)]
	[Guid("0002442A-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IParameter
	{
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060018E2 RID: 6370
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060018E3 RID: 6371
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060018E4 RID: 6372
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060018E5 RID: 6373
		// (set) Token: 0x060018E6 RID: 6374
		[DispId(722)]
		XlParameterDataType DataType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x060018E7 RID: 6375
		[DispId(108)]
		XlParameterType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x060018E8 RID: 6376
		[DispId(1599)]
		string PromptString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x060018E9 RID: 6377
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x060018EA RID: 6378
		[DispId(1600)]
		Range SourceRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x060018EB RID: 6379
		// (set) Token: 0x060018EC RID: 6380
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060018ED RID: 6381
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetParam([In] XlParameterType Type, [MarshalAs(UnmanagedType.Struct)] [In] object Value);

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x060018EE RID: 6382
		// (set) Token: 0x060018EF RID: 6383
		[DispId(1879)]
		bool RefreshOnChange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
