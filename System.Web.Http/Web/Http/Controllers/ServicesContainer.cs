using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	/// <summary>An abstract class that provides a container for services used by ASP.NET Web API.</summary>
	// Token: 0x0200009C RID: 156
	public abstract class ServicesContainer : IDisposable
	{
		/// <summary>Gets a service instance of a specified type.</summary>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000368 RID: 872
		public abstract object GetService(Type serviceType);

		/// <summary>Gets a collection of service instanes of a specified type.</summary>
		/// <returns>A collection of service instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000369 RID: 873
		public abstract IEnumerable<object> GetServices(Type serviceType);

		/// <summary>Gets a mutable list of service instances of a specified type.</summary>
		/// <returns>A mutable list of service instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x0600036A RID: 874
		protected abstract List<object> GetServiceInstances(Type serviceType);

		/// <summary>Removes the cached values for a single service type.</summary>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x0600036B RID: 875 RVA: 0x0000DC7D File Offset: 0x0000BE7D
		protected virtual void ResetCache(Type serviceType)
		{
		}

		/// <summary> Determine whether the service type should be fetched with GetService or GetServices.  </summary>
		/// <returns>true iff the service is singular. </returns>
		/// <param name="serviceType">type of service to query</param>
		// Token: 0x0600036C RID: 876
		public abstract bool IsSingleService(Type serviceType);

		/// <summary> Adds a service to the end of services list for the given service type.  </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance.</param>
		// Token: 0x0600036D RID: 877 RVA: 0x0000DC7F File Offset: 0x0000BE7F
		public void Add(Type serviceType, object service)
		{
			this.Insert(serviceType, int.MaxValue, service);
		}

		/// <summary> Adds the services of the specified collection to the end of the services list for the given service type. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="services">The services to add.</param>
		// Token: 0x0600036E RID: 878 RVA: 0x0000DC8E File Offset: 0x0000BE8E
		public void AddRange(Type serviceType, IEnumerable<object> services)
		{
			this.InsertRange(serviceType, int.MaxValue, services);
		}

		/// <summary> Removes all the service instances of the given service type.  </summary>
		/// <param name="serviceType">The service type to clear from the services list.</param>
		// Token: 0x0600036F RID: 879 RVA: 0x0000DC9D File Offset: 0x0000BE9D
		public virtual void Clear(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (this.IsSingleService(serviceType))
			{
				this.ClearSingle(serviceType);
			}
			else
			{
				this.ClearMultiple(serviceType);
			}
			this.ResetCache(serviceType);
		}

		/// <summary>Removes a single-instance service type.</summary>
		/// <param name="serviceType">The service type to remove.</param>
		// Token: 0x06000370 RID: 880
		protected abstract void ClearSingle(Type serviceType);

		/// <summary>Removes all instances of a multi-instance service type.</summary>
		/// <param name="serviceType">The service type to remove.</param>
		// Token: 0x06000371 RID: 881 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		protected virtual void ClearMultiple(Type serviceType)
		{
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.Clear();
		}

		/// <summary> Searches for a service that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence. </summary>
		/// <returns>The zero-based index of the first occurrence, if found; otherwise, -1.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="match">The delegate that defines the conditions of the element to search for. </param>
		// Token: 0x06000372 RID: 882 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		public int FindIndex(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			return serviceInstances.FindIndex(match);
		}

		/// <summary> Inserts a service into the collection at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index at which the service should be inserted. If <see cref="F:System.Int32.MaxValue" /> is passed, ensures the element is added to the end.</param>
		/// <param name="service">The service to insert.</param>
		// Token: 0x06000373 RID: 883 RVA: 0x0000DD30 File Offset: 0x0000BF30
		public void Insert(Type serviceType, int index, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			if (!serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.Insert(index, service);
			this.ResetCache(serviceType);
		}

		/// <summary> Inserts the elements of the collection into the service list at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index at which the new elements should be inserted. If <see cref="F:System.Int32.MaxValue" /> is passed, ensures the elements are added to the end.</param>
		/// <param name="services">The collection of services to insert.</param>
		// Token: 0x06000374 RID: 884 RVA: 0x0000DDEC File Offset: 0x0000BFEC
		public void InsertRange(Type serviceType, int index, IEnumerable<object> services)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			object[] array = (from svc in services
			where svc != null
			select svc).ToArray<object>();
			object obj = array.FirstOrDefault((object svc) => !serviceType.IsAssignableFrom(svc.GetType()));
			if (obj != null)
			{
				throw Error.Argument("services", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					obj.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.InsertRange(index, array);
			this.ResetCache(serviceType);
		}

		/// <summary> Removes the first occurrence of the given service from the service list for the given service type. </summary>
		/// <returns>true if the item is successfully removed; otherwise, false.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance to remove.</param>
		// Token: 0x06000375 RID: 885 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		public bool Remove(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			bool result = serviceInstances.Remove(service);
			this.ResetCache(serviceType);
			return result;
		}

		/// <summary> Removes all the elements that match the conditions defined by the specified predicate. </summary>
		/// <returns>The number of elements removed from the list.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="match">The delegate that defines the conditions of the elements to remove.</param>
		// Token: 0x06000376 RID: 886 RVA: 0x0000DF20 File Offset: 0x0000C120
		public int RemoveAll(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			int result = serviceInstances.RemoveAll(match);
			this.ResetCache(serviceType);
			return result;
		}

		/// <summary> Removes the service at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index of the service to remove.</param>
		// Token: 0x06000377 RID: 887 RVA: 0x0000DF68 File Offset: 0x0000C168
		public void RemoveAt(Type serviceType, int index)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.RemoveAt(index);
			this.ResetCache(serviceType);
		}

		/// <summary> Replaces all existing services for the given service type with the given service instance. This works for both singular and plural services.  </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance.</param>
		// Token: 0x06000378 RID: 888 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
		public void Replace(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service != null && !serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			if (this.IsSingleService(serviceType))
			{
				this.ReplaceSingle(serviceType, service);
			}
			else
			{
				this.ReplaceMultiple(serviceType, service);
			}
			this.ResetCache(serviceType);
		}

		/// <summary>Replaces a single-instance service of a specified type.</summary>
		/// <param name="serviceType">The service type. </param>
		/// <param name="service">The service instance.</param>
		// Token: 0x06000379 RID: 889
		protected abstract void ReplaceSingle(Type serviceType, object service);

		/// <summary>Replaces all instances of a multi-instance service with a new instance.</summary>
		/// <param name="serviceType">The type of service.</param>
		/// <param name="service">The service instance that will replace the current services of this type.</param>
		// Token: 0x0600037A RID: 890 RVA: 0x0000E026 File Offset: 0x0000C226
		protected virtual void ReplaceMultiple(Type serviceType, object service)
		{
			this.RemoveAll(serviceType, (object _) => true);
			this.Insert(serviceType, 0, service);
		}

		/// <summary> Replaces all existing services for the given service type with the given service instances. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="services">The service instances.</param>
		// Token: 0x0600037B RID: 891 RVA: 0x0000E059 File Offset: 0x0000C259
		public void ReplaceRange(Type serviceType, IEnumerable<object> services)
		{
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			this.RemoveAll(serviceType, (object _) => true);
			this.InsertRange(serviceType, 0, services);
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x0600037C RID: 892 RVA: 0x0000E097 File Offset: 0x0000C297
		public virtual void Dispose()
		{
		}
	}
}
