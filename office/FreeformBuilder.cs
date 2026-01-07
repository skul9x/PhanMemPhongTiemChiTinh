using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005B RID: 91
	[Guid("000C0315-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface FreeformBuilder : _IMsoDispObj
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600028F RID: 655
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000290 RID: 656
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000291 RID: 657
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000292 RID: 658
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x06000293 RID: 659
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}
