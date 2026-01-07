using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000179 RID: 377
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000209CE-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNodes : IEnumerable
	{
		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001167 RID: 4455
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001168 RID: 4456
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001169 RID: 4457
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600116A RID: 4458
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600116B RID: 4459
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600116C RID: 4460
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index);

		// Token: 0x0600116D RID: 4461
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeNode Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x0600116E RID: 4462
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEditingType([In] int Index, [In] MsoEditingType EditingType);

		// Token: 0x0600116F RID: 4463
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPosition([In] int Index, [In] float X1, [In] float Y1);

		// Token: 0x06001170 RID: 4464
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSegmentType([In] int Index, [In] MsoSegmentType SegmentType);

		// Token: 0x06001171 RID: 4465
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([In] int Index, [In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);
	}
}
