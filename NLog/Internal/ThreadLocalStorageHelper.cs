using System;
using System.Threading;

namespace NLog.Internal
{
	/// <summary>
	/// Helper for dealing with thread-local storage.
	/// </summary>
	// Token: 0x02000088 RID: 136
	internal static class ThreadLocalStorageHelper
	{
		/// <summary>
		/// Allocates the data slot for storing thread-local information.
		/// </summary>
		/// <returns>Allocated slot key.</returns>
		// Token: 0x06000335 RID: 821 RVA: 0x0000A3C2 File Offset: 0x000085C2
		public static object AllocateDataSlot()
		{
			return Thread.AllocateDataSlot();
		}

		/// <summary>
		/// Gets the data for a slot in thread-local storage.
		/// </summary>
		/// <typeparam name="T">Type of the data.</typeparam>
		/// <param name="slot">The slot to get data for.</param>
		/// <returns>
		/// Slot data (will create T if null).
		/// </returns>
		// Token: 0x06000336 RID: 822 RVA: 0x0000A3CC File Offset: 0x000085CC
		public static T GetDataForSlot<T>(object slot) where T : class, new()
		{
			LocalDataStoreSlot slot2 = (LocalDataStoreSlot)slot;
			object obj = Thread.GetData(slot2);
			if (obj == null)
			{
				obj = Activator.CreateInstance<T>();
				Thread.SetData(slot2, obj);
			}
			return (T)((object)obj);
		}
	}
}
