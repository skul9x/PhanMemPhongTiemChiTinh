using System;
using System.Security.Permissions;

namespace System.Threading
{
	/// <summary>Provides lazy initialization routines.</summary>
	// Token: 0x02000511 RID: 1297
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public static class LazyInitializer
	{
		/// <summary>Initializes a target reference type with the type's default constructor if the target has not already been initialized.</summary>
		/// <returns>The initialized reference of type .</returns>
		/// <param name="target">A reference of type  to initialize if it has not already been initialized.</param>
		/// <typeparam name="T">The refence type of the reference to be initialized.</typeparam>
		/// <exception cref="T:System.MemberAccessException">Permissions to access the constructor of type  were missing.</exception>
		/// <exception cref="T:System.MissingMemberException">Type  does not have a default constructor.</exception>
		// Token: 0x06003DB8 RID: 15800 RVA: 0x000E5425 File Offset: 0x000E3625
		[__DynamicallyInvokable]
		public static T EnsureInitialized<T>(ref T target) where T : class
		{
			if (Volatile.Read<T>(ref target) != null)
			{
				return target;
			}
			return LazyInitializer.EnsureInitializedCore<T>(ref target, LazyHelpers<T>.s_activatorFactorySelector);
		}

		/// <summary>Initializes a target reference type using the specified function if it has not already been initialized.</summary>
		/// <returns>The initialized reference of type .</returns>
		/// <param name="target">The reference of type  to initialize if it has not already been initialized.</param>
		/// <param name="valueFactory">The <see cref="T:System.Func{T}" /> invoked to initialize the reference.</param>
		/// <typeparam name="T">The reference type of the reference to be initialized.</typeparam>
		/// <exception cref="T:System.MissingMemberException">Type  does not have a default constructor.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="valueFactory" /> returned null.</exception>
		// Token: 0x06003DB9 RID: 15801 RVA: 0x000E5446 File Offset: 0x000E3646
		[__DynamicallyInvokable]
		public static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) where T : class
		{
			if (Volatile.Read<T>(ref target) != null)
			{
				return target;
			}
			return LazyInitializer.EnsureInitializedCore<T>(ref target, valueFactory);
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x000E5464 File Offset: 0x000E3664
		private static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) where T : class
		{
			T t = valueFactory();
			if (t == null)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Lazy_StaticInit_InvalidOperation"));
			}
			Interlocked.CompareExchange<T>(ref target, t, default(T));
			return target;
		}

		/// <summary>Initializes a target reference or value type with its default constructor if it has not already been initialized.</summary>
		/// <returns>The initialized value of type .</returns>
		/// <param name="target">A reference or value of type  to initialize if it has not already been initialized.</param>
		/// <param name="initialized">A reference to a boolean that determines whether the target has already been initialized.</param>
		/// <param name="syncLock">A reference to an object used as the mutually exclusive lock for initializing <paramref name="target" />. If syncLock is null, a new object will be instantiated.</param>
		/// <typeparam name="T">The type of the reference to be initialized.</typeparam>
		// Token: 0x06003DBB RID: 15803 RVA: 0x000E54A7 File Offset: 0x000E36A7
		[__DynamicallyInvokable]
		public static T EnsureInitialized<T>(ref T target, ref bool initialized, ref object syncLock)
		{
			if (Volatile.Read(ref initialized))
			{
				return target;
			}
			return LazyInitializer.EnsureInitializedCore<T>(ref target, ref initialized, ref syncLock, LazyHelpers<T>.s_activatorFactorySelector);
		}

		/// <summary>Initializes a target reference or value type with a specified function if it has not already been initialized.</summary>
		/// <returns>The initialized value of type .</returns>
		/// <param name="target">A reference or value of type  to initialize if it has not already been initialized.</param>
		/// <param name="initialized">A reference to a boolean that determines whether the target has already been initialized.</param>
		/// <param name="syncLock">A reference to an object used as the mutually exclusive lock for initializing <paramref name="target" />. If syncLock is null, a new object will be instantiated.</param>
		/// <param name="valueFactory">The <see cref="T:System.Func{T}" /> invoked to initialize the reference or value.</param>
		/// <typeparam name="T">The type of the reference to be initialized.</typeparam>
		// Token: 0x06003DBC RID: 15804 RVA: 0x000E54C5 File Offset: 0x000E36C5
		[__DynamicallyInvokable]
		public static T EnsureInitialized<T>(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory)
		{
			if (Volatile.Read(ref initialized))
			{
				return target;
			}
			return LazyInitializer.EnsureInitializedCore<T>(ref target, ref initialized, ref syncLock, valueFactory);
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x000E54E0 File Offset: 0x000E36E0
		private static T EnsureInitializedCore<T>(ref T target, ref bool initialized, ref object syncLock, Func<T> valueFactory)
		{
			object obj = syncLock;
			if (obj == null)
			{
				object obj2 = new object();
				obj = Interlocked.CompareExchange(ref syncLock, obj2, null);
				if (obj == null)
				{
					obj = obj2;
				}
			}
			object obj3 = obj;
			lock (obj3)
			{
				if (!Volatile.Read(ref initialized))
				{
					target = valueFactory();
					Volatile.Write(ref initialized, true);
				}
			}
			return target;
		}
	}
}
