using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002FE RID: 766
	[Guid("0002447D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[ComImport]
	public interface ListDataFormat
	{
		// Token: 0x17001FC0 RID: 8128
		// (get) Token: 0x06003ECA RID: 16074
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FC1 RID: 8129
		// (get) Token: 0x06003ECB RID: 16075
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FC2 RID: 8130
		// (get) Token: 0x06003ECC RID: 16076
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FC3 RID: 8131
		// (get) Token: 0x06003ECD RID: 16077
		[DispId(0)]
		[IndexerName("_Default")]
		XlListDataType _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FC4 RID: 8132
		// (get) Token: 0x06003ECE RID: 16078
		[DispId(2348)]
		object Choices { [DispId(2348)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FC5 RID: 8133
		// (get) Token: 0x06003ECF RID: 16079
		[DispId(2349)]
		int DecimalPlaces { [DispId(2349)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FC6 RID: 8134
		// (get) Token: 0x06003ED0 RID: 16080
		[DispId(2350)]
		object DefaultValue { [DispId(2350)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FC7 RID: 8135
		// (get) Token: 0x06003ED1 RID: 16081
		[DispId(2351)]
		bool IsPercent { [DispId(2351)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FC8 RID: 8136
		// (get) Token: 0x06003ED2 RID: 16082
		[DispId(2352)]
		int lcid { [DispId(2352)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FC9 RID: 8137
		// (get) Token: 0x06003ED3 RID: 16083
		[DispId(2353)]
		int MaxCharacters { [DispId(2353)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FCA RID: 8138
		// (get) Token: 0x06003ED4 RID: 16084
		[DispId(2354)]
		object MaxNumber { [DispId(2354)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FCB RID: 8139
		// (get) Token: 0x06003ED5 RID: 16085
		[DispId(2355)]
		object MinNumber { [DispId(2355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FCC RID: 8140
		// (get) Token: 0x06003ED6 RID: 16086
		[DispId(2356)]
		bool Required { [DispId(2356)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FCD RID: 8141
		// (get) Token: 0x06003ED7 RID: 16087
		[DispId(108)]
		XlListDataType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FCE RID: 8142
		// (get) Token: 0x06003ED8 RID: 16088
		[DispId(296)]
		bool ReadOnly { [DispId(296)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FCF RID: 8143
		// (get) Token: 0x06003ED9 RID: 16089
		[DispId(2357)]
		bool AllowFillIn { [DispId(2357)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
