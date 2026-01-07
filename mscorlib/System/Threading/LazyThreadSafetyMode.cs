using System;

namespace System.Threading
{
	/// <summary>Specifies how a <see cref="T:System.Lazy`1" /> instance synchronizes access among multiple threads.</summary>
	// Token: 0x02000510 RID: 1296
	[__DynamicallyInvokable]
	public enum LazyThreadSafetyMode
	{
		/// <summary>The <see cref="T:System.Lazy`1" /> instance is not thread safe; if the instance is accessed from multiple threads, its behavior is undefined. Use this mode only when high performance is crucial and the <see cref="T:System.Lazy`1" /> instance is guaranteed never to be initialized from more than one thread. If the initialization method (or the default constructor, if there is no initialization method) throws an exception when the <see cref="T:System.Lazy`1" /> instance is initialized, the exception is cached and thrown again on subsequent calls to the <see cref="P:System.Lazy`1.Value" /> property and the <see cref="M:System.Lazy`1.ToString" /> method. If the initialization method recursively accesses the <see cref="P:System.Lazy`1.Value" /> property of the <see cref="T:System.Lazy`1" /> instance, an <see cref="T:System.InvalidOperationException" /> is thrown.</summary>
		// Token: 0x040019B8 RID: 6584
		[__DynamicallyInvokable]
		None,
		/// <summary>When multiple threads try to initialize a <see cref="T:System.Lazy`1" /> instance simultaneously, all threads are allowed to run the initialization method (or the default constructor, if there is no initialization method). The first thread to complete initialization sets the value of the <see cref="T:System.Lazy`1" /> instance. That value is returned to any other threads that were simultaneously running the initialization method, unless the initialization method throws exceptions on those threads. Any instances of <paramref name="T" /> that were created by the competing threads are discarded. If the initialization method throws an exception on any thread, the exception is propagated out of the <see cref="P:System.Lazy`1.Value" /> property or the <see cref="M:System.Lazy`1.ToString" /> method. In that case, the <see cref="T:System.Lazy`1" /> instance is not initialized, the value of the <see cref="P:System.Lazy`1.IsValueCreated" /> property remains false, and subsequent calls to the <see cref="P:System.Lazy`1.Value" /> property cause the initialization method to run again. The exception is not cached. If the initialization method recursively accesses the <see cref="P:System.Lazy`1.Value" /> property of the <see cref="T:System.Lazy`1" /> instance, no exception is thrown.</summary>
		// Token: 0x040019B9 RID: 6585
		[__DynamicallyInvokable]
		PublicationOnly,
		/// <summary>Locks are used to ensure that only a single thread can initialize a <see cref="T:System.Lazy`1" /> instance in a thread-safe manner. If the initialization method (or the default constructor, if there is no initialization method) uses locks internally, deadlocks can occur. If the initialization method throws an exception when the <see cref="T:System.Lazy`1" /> is initialized, the exception is cached and thrown again on subsequent calls to the <see cref="P:System.Lazy`1.Value" /> property and the <see cref="M:System.Lazy`1.ToString" /> method. If the initialization method recursively accesses the <see cref="P:System.Lazy`1.Value" /> property of the <see cref="T:System.Lazy`1" /> instance, an <see cref="T:System.InvalidOperationException" /> is thrown. </summary>
		// Token: 0x040019BA RID: 6586
		[__DynamicallyInvokable]
		ExecutionAndPublication
	}
}
