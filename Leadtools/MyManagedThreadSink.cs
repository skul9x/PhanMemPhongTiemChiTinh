using System;

// Token: 0x0200043F RID: 1087
internal class MyManagedThreadSink
{
	// Token: 0x06000E88 RID: 3720 RVA: 0x000DD05C File Offset: 0x000DC45C
	public unsafe static void DoWork(object data)
	{
		void* ptr = ((IntPtr)data).ToPointer();
		object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.Void*), ptr, *(long*)ptr);
	}
}
