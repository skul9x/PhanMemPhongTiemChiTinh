using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel;

namespace Castle.Windsor
{
	// Token: 0x0200002C RID: 44
	public interface IWindsorContainer : IServiceProviderEx, IServiceProvider, IDisposable
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600011D RID: 285
		string Name { get; }

		// Token: 0x0600011E RID: 286
		void AddFacility(string key, IFacility facility);

		// Token: 0x0600011F RID: 287
		void AddComponent(string key, Type classType);

		// Token: 0x06000120 RID: 288
		void AddComponent(string key, Type serviceType, Type classType);

		// Token: 0x06000121 RID: 289
		void AddComponentWithLifestyle(string key, Type classType, LifestyleType lifestyle);

		// Token: 0x06000122 RID: 290
		void AddComponentWithLifestyle(string key, Type serviceType, Type classType, LifestyleType lifestyle);

		// Token: 0x06000123 RID: 291
		void AddComponentWithProperties(string key, Type classType, IDictionary extendedProperties);

		// Token: 0x06000124 RID: 292
		void AddComponentWithProperties(string key, Type serviceType, Type classType, IDictionary extendedProperties);

		// Token: 0x06000125 RID: 293
		void AddComponent<T>();

		// Token: 0x06000126 RID: 294
		void AddComponent<T>(string key);

		// Token: 0x06000127 RID: 295
		void AddComponentWithLifestyle<T>(LifestyleType lifestyle);

		// Token: 0x06000128 RID: 296
		void AddComponentWithLifestyle<T>(string key, LifestyleType lifestyle);

		// Token: 0x06000129 RID: 297
		void AddComponent<I, T>() where T : class;

		// Token: 0x0600012A RID: 298
		void AddComponent<I, T>(string key) where T : class;

		// Token: 0x0600012B RID: 299
		void AddComponentWithLifestyle<I, T>(LifestyleType lifestyle) where T : class;

		// Token: 0x0600012C RID: 300
		void AddComponentWithLifestyle<I, T>(string key, LifestyleType lifestyle) where T : class;

		// Token: 0x0600012D RID: 301
		void AddComponentWithProperties<T>(IDictionary extendedProperties);

		// Token: 0x0600012E RID: 302
		void AddComponentWithProperties<T>(string key, IDictionary extendedProperties);

		// Token: 0x0600012F RID: 303
		void AddComponentWithLifestyle<I, T>(IDictionary extendedProperties) where T : class;

		// Token: 0x06000130 RID: 304
		void AddComponentWithLifestyle<I, T>(string key, IDictionary extendedProperties) where T : class;

		// Token: 0x06000131 RID: 305
		object Resolve(string key);

		// Token: 0x06000132 RID: 306
		object Resolve(string key, IDictionary arguments);

		// Token: 0x06000133 RID: 307
		object Resolve(string key, Type service);

		// Token: 0x06000134 RID: 308
		object Resolve(Type service);

		// Token: 0x06000135 RID: 309
		object Resolve(Type service, IDictionary arguments);

		// Token: 0x06000136 RID: 310
		void Release(object instance);

		// Token: 0x06000137 RID: 311
		void AddChildContainer(IWindsorContainer childContainer);

		// Token: 0x06000138 RID: 312
		void RemoveChildContainer(IWindsorContainer childContainer);

		// Token: 0x17000032 RID: 50
		object this[string key]
		{
			get;
		}

		// Token: 0x17000033 RID: 51
		object this[Type service]
		{
			get;
		}

		// Token: 0x0600013B RID: 315
		IWindsorContainer GetChildContainer(string name);

		// Token: 0x0600013C RID: 316
		T Resolve<T>();

		// Token: 0x0600013D RID: 317
		T Resolve<T>(IDictionary arguments);

		// Token: 0x0600013E RID: 318
		T Resolve<T>(string key);

		// Token: 0x0600013F RID: 319
		T Resolve<T>(string key, IDictionary arguments);

		// Token: 0x06000140 RID: 320
		object Resolve(string key, Type service, IDictionary arguments);

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000141 RID: 321
		IKernel Kernel { get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000142 RID: 322
		// (set) Token: 0x06000143 RID: 323
		IWindsorContainer Parent { get; set; }
	}
}
