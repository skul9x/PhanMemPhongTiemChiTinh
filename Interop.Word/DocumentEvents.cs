using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000190 RID: 400
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("000209F6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DocumentEvents
	{
		// Token: 0x06001303 RID: 4867
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void New();

		// Token: 0x06001304 RID: 4868
		[DispId(5)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06001305 RID: 4869
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Close();
	}
}
