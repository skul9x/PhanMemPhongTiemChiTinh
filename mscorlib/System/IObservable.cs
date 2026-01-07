using System;

namespace System
{
	/// <summary>Defines a provider for push-based notification.</summary>
	/// <typeparam name="T">The object that provides notification information.This type parameter is covariant. That is, you can use either the type you specified or any type that is more derived. For more information about covariance and contravariance, see Covariance and Contravariance in Generics.</typeparam>
	// Token: 0x020000F2 RID: 242
	[__DynamicallyInvokable]
	public interface IObservable<out T>
	{
		/// <summary>Notifies the provider that an observer is to receive notifications.</summary>
		/// <returns>The observer's interface that enables resources to be disposed.</returns>
		/// <param name="observer">The object that is to receive notifications.</param>
		// Token: 0x06000F03 RID: 3843
		[__DynamicallyInvokable]
		IDisposable Subscribe(IObserver<T> observer);
	}
}
