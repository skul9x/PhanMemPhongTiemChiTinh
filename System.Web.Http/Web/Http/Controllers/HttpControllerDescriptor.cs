using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Reflection;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.Internal;

namespace System.Web.Http.Controllers
{
	/// <summary>Represents information that describes the HTTP controller.</summary>
	// Token: 0x02000048 RID: 72
	public class HttpControllerDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpControllerDescriptor" /> class.</summary>
		/// <param name="configuration">The configuration.</param>
		/// <param name="controllerName">The controller name.</param>
		/// <param name="controllerType">The controller type.</param>
		// Token: 0x0600018F RID: 399 RVA: 0x00007C98 File Offset: 0x00005E98
		public HttpControllerDescriptor(HttpConfiguration configuration, string controllerName, Type controllerType)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (controllerName == null)
			{
				throw Error.ArgumentNull("controllerName");
			}
			if (controllerType == null)
			{
				throw Error.ArgumentNull("controllerType");
			}
			this._configuration = configuration;
			this._controllerName = controllerName;
			this._controllerType = controllerType;
			this.Initialize();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpControllerDescriptor" /> class.</summary>
		// Token: 0x06000190 RID: 400 RVA: 0x00007D01 File Offset: 0x00005F01
		public HttpControllerDescriptor()
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007D14 File Offset: 0x00005F14
		internal HttpControllerDescriptor(HttpConfiguration configuration)
		{
			this.Initialize(configuration);
		}

		/// <summary>Gets the properties associated with this instance.</summary>
		/// <returns>The properties associated with this instance.</returns>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00007D2E File Offset: 0x00005F2E
		public virtual ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>Gets or sets the configurations associated with the controller.</summary>
		/// <returns>The configurations associated with the controller.</returns>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007D36 File Offset: 0x00005F36
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007D3E File Offset: 0x00005F3E
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._configuration = value;
			}
		}

		/// <summary>Gets or sets the name of the controller.</summary>
		/// <returns>The name of the controller.</returns>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007D50 File Offset: 0x00005F50
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007D58 File Offset: 0x00005F58
		public string ControllerName
		{
			get
			{
				return this._controllerName;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerName = value;
			}
		}

		/// <summary>Gets or sets the type of the controller.</summary>
		/// <returns>The type of the controller.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007D6A File Offset: 0x00005F6A
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00007D72 File Offset: 0x00005F72
		public Type ControllerType
		{
			get
			{
				return this._controllerType;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerType = value;
			}
		}

		/// <summary>Creates a controller instance for the given <see cref="T:System.Net.Http.HttpRequestMessage" />.</summary>
		/// <returns>The created controller instance.</returns>
		/// <param name="request">The request message</param>
		// Token: 0x06000199 RID: 409 RVA: 0x00007D8C File Offset: 0x00005F8C
		public virtual IHttpController CreateController(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			IHttpControllerActivator httpControllerActivator = this.Configuration.Services.GetHttpControllerActivator();
			return httpControllerActivator.Create(request, this, this.ControllerType);
		}

		/// <summary>Returns a collection of filters associated with the controller.</summary>
		/// <returns>A collection of filters associated with the controller.</returns>
		// Token: 0x0600019A RID: 410 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public virtual Collection<IFilter> GetFilters()
		{
			return this.GetCustomAttributes<IFilter>();
		}

		/// <summary>Retrieves a collection of custom attributes of the controller.</summary>
		/// <returns>A collection of custom attributes</returns>
		/// <typeparam name="T">The type of the object.</typeparam>
		// Token: 0x0600019B RID: 411 RVA: 0x00007DD0 File Offset: 0x00005FD0
		public virtual Collection<T> GetCustomAttributes<T>() where T : class
		{
			if (this._attrCached == null)
			{
				MemberInfo controllerType = this.ControllerType;
				bool inherit = true;
				this._attrCached = controllerType.GetCustomAttributes(inherit);
			}
			return new Collection<T>(TypeHelper.OfType<T>(this._attrCached));
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007E09 File Offset: 0x00006009
		internal void Initialize(HttpConfiguration configuration)
		{
			this._configuration = configuration;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007E12 File Offset: 0x00006012
		private void Initialize()
		{
			HttpControllerDescriptor.InvokeAttributesOnControllerType(this, this.ControllerType);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007E20 File Offset: 0x00006020
		private static void InvokeAttributesOnControllerType(HttpControllerDescriptor controllerDescriptor, Type type)
		{
			if (type == null)
			{
				return;
			}
			HttpControllerDescriptor.InvokeAttributesOnControllerType(controllerDescriptor, type.BaseType);
			bool inherit = false;
			object[] customAttributes = type.GetCustomAttributes(inherit);
			foreach (object obj in customAttributes)
			{
				IControllerConfiguration controllerConfiguration = obj as IControllerConfiguration;
				if (controllerConfiguration != null)
				{
					HttpConfiguration configuration = controllerDescriptor.Configuration;
					HttpControllerSettings httpControllerSettings = new HttpControllerSettings(configuration);
					controllerConfiguration.Initialize(httpControllerSettings, controllerDescriptor);
					controllerDescriptor.Configuration = HttpConfiguration.ApplyControllerSettings(httpControllerSettings, configuration);
				}
			}
		}

		// Token: 0x04000075 RID: 117
		private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

		// Token: 0x04000076 RID: 118
		private HttpConfiguration _configuration;

		// Token: 0x04000077 RID: 119
		private string _controllerName;

		// Token: 0x04000078 RID: 120
		private Type _controllerType;

		// Token: 0x04000079 RID: 121
		private object[] _attrCached;
	}
}
