using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200026C RID: 620
	[Guid("FE0971F0-5E60-4985-BCDA-95CB0B8E0308")]
	[TypeLibType(4288)]
	[ComImport]
	public interface XMLSchemaReference
	{
		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06001E31 RID: 7729
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06001E32 RID: 7730
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06001E33 RID: 7731
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06001E34 RID: 7732
		[DispId(2)]
		string NamespaceURI { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06001E35 RID: 7733
		[DispId(3)]
		string Location { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001E36 RID: 7734
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E37 RID: 7735
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reload();
	}
}
