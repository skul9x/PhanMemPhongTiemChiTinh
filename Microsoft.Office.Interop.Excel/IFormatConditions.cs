using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016D RID: 365
	[TypeLibType(4112)]
	[Guid("00024424-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFormatConditions : IEnumerable
	{
		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600181C RID: 6172
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x0600181D RID: 6173
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x0600181E RID: 6174
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x0600181F RID: 6175
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001820 RID: 6176
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001821 RID: 6177
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Add([In] XlFormatConditionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object String, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextOperator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DateOperator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScopeType);

		// Token: 0x17000B0F RID: 2831
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x06001823 RID: 6179
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001824 RID: 6180
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001825 RID: 6181
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddColorScale([In] int ColorScaleType);

		// Token: 0x06001826 RID: 6182
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddDatabar();

		// Token: 0x06001827 RID: 6183
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddIconSetCondition();

		// Token: 0x06001828 RID: 6184
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddTop10();

		// Token: 0x06001829 RID: 6185
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddAboveAverage();

		// Token: 0x0600182A RID: 6186
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object AddUniqueValues();
	}
}
