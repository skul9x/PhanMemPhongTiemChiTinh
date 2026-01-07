using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	/// <summary>Provides information about the action methods.</summary>
	// Token: 0x02000038 RID: 56
	public abstract class HttpActionDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" /> class.</summary>
		// Token: 0x0600012B RID: 299 RVA: 0x0000649F File Offset: 0x0000469F
		protected HttpActionDescriptor()
		{
			this._filterPipeline = new Lazy<Collection<FilterInfo>>(new Func<Collection<FilterInfo>>(this.InitializeFilterPipeline));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" /> class with specified information that describes the controller of the action.</summary>
		/// <param name="controllerDescriptor">The information that describes the controller of the action.</param>
		// Token: 0x0600012C RID: 300 RVA: 0x000064D4 File Offset: 0x000046D4
		protected HttpActionDescriptor(HttpControllerDescriptor controllerDescriptor) : this()
		{
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			this._controllerDescriptor = controllerDescriptor;
			this._configuration = this._controllerDescriptor.Configuration;
		}

		/// <summary>Gets the name of the action.</summary>
		/// <returns>The name of the action.</returns>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600012D RID: 301
		public abstract string ActionName { get; }

		/// <summary>Gets or sets the action configuration.</summary>
		/// <returns>The action configuration.</returns>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00006502 File Offset: 0x00004702
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000650A File Offset: 0x0000470A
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

		/// <summary>Gets or sets the binding that describes the action.</summary>
		/// <returns>The binding that describes the action.</returns>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000651C File Offset: 0x0000471C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x0000655E File Offset: 0x0000475E
		public virtual HttpActionBinding ActionBinding
		{
			get
			{
				if (this._actionBinding == null)
				{
					ServicesContainer services = this._controllerDescriptor.Configuration.Services;
					IActionValueBinder actionValueBinder = services.GetActionValueBinder();
					HttpActionBinding binding = actionValueBinder.GetBinding(this);
					this._actionBinding = binding;
				}
				return this._actionBinding;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._actionBinding = value;
			}
		}

		/// <summary>Gets the information that describes the controller of the action.</summary>
		/// <returns>The information that describes the controller of the action.</returns>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00006570 File Offset: 0x00004770
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00006578 File Offset: 0x00004778
		public HttpControllerDescriptor ControllerDescriptor
		{
			get
			{
				return this._controllerDescriptor;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerDescriptor = value;
			}
		}

		/// <summary>Gets the return type of the descriptor.</summary>
		/// <returns>The return type of the descriptor.</returns>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000134 RID: 308
		public abstract Type ReturnType { get; }

		/// <summary>Gets the converter for correctly transforming the result of calling <see cref="M:System.Web.Http.Controllers.HttpActionDescriptor.ExecuteAsync(System.Web.Http.Controllers.HttpControllerContext,System.Collections.Generic.IDictionary{System.String,System.Object})" />" into an instance of <see cref="T:System.Net.Http.HttpResponseMessage" />.</summary>
		/// <returns>The action result converter.</returns>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000658A File Offset: 0x0000478A
		public virtual IActionResultConverter ResultConverter
		{
			get
			{
				if (this._converter == null)
				{
					this._converter = HttpActionDescriptor.GetResultConverter(this.ReturnType);
				}
				return this._converter;
			}
		}

		/// <summary>Gets the collection of supported HTTP methods for the descriptor.</summary>
		/// <returns>The collection of supported HTTP methods for the descriptor.</returns>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000136 RID: 310 RVA: 0x000065AB File Offset: 0x000047AB
		public virtual Collection<HttpMethod> SupportedHttpMethods
		{
			get
			{
				return this._supportedHttpMethods;
			}
		}

		/// <summary>Gets the properties associated with this instance.</summary>
		/// <returns>The properties associated with this instance.</returns>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000065B3 File Offset: 0x000047B3
		public virtual ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._properties;
			}
		}

		/// <summary>Returns the custom attributes associated with the action descriptor.</summary>
		/// <returns>The custom attributes associated with the action descriptor.</returns>
		/// <typeparam name="T">The action descriptor.</typeparam>
		// Token: 0x06000138 RID: 312 RVA: 0x000065BB File Offset: 0x000047BB
		public virtual Collection<T> GetCustomAttributes<T>() where T : class
		{
			return new Collection<T>();
		}

		/// <summary>Retrieves the filters for the action descriptor.</summary>
		/// <returns>The filters for the action descriptor.</returns>
		// Token: 0x06000139 RID: 313 RVA: 0x000065C2 File Offset: 0x000047C2
		public virtual Collection<IFilter> GetFilters()
		{
			return new Collection<IFilter>();
		}

		/// <summary>Retrieves the parameters for the action descriptor.</summary>
		/// <returns>The parameters for the action descriptor.</returns>
		// Token: 0x0600013A RID: 314
		public abstract Collection<HttpParameterDescriptor> GetParameters();

		// Token: 0x0600013B RID: 315 RVA: 0x000065CC File Offset: 0x000047CC
		internal static IActionResultConverter GetResultConverter(Type type)
		{
			if (type != null && type.IsGenericParameter)
			{
				throw Error.InvalidOperation(SRResources.HttpActionDescriptor_NoConverterForGenericParamterTypeExists, new object[]
				{
					type
				});
			}
			if (type == null)
			{
				return HttpActionDescriptor._voidResultConverter;
			}
			if (typeof(HttpResponseMessage).IsAssignableFrom(type))
			{
				return HttpActionDescriptor._responseMessageResultConverter;
			}
			Type instanceType = typeof(ValueResultConverter<>).MakeGenericType(new Type[]
			{
				type
			});
			return TypeActivator.Create<IActionResultConverter>(instanceType)();
		}

		/// <summary>Executes the described action and returns a <see cref="T:System.Threading.Tasks.Task`1" /> that once completed will contain the return value of the action.</summary>
		/// <returns>A <see cref="T:System.Threading.Tasks.Task`1" /> that once completed will contain the return value of the action.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="arguments">A list of arguments.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x0600013C RID: 316
		public abstract Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken);

		/// <summary>Retrieves the filters for the given configuration and action.</summary>
		/// <returns>The filters for the given configuration and action.</returns>
		// Token: 0x0600013D RID: 317 RVA: 0x0000664F File Offset: 0x0000484F
		public virtual Collection<FilterInfo> GetFilterPipeline()
		{
			return this._filterPipeline.Value;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006670 File Offset: 0x00004870
		private Collection<FilterInfo> InitializeFilterPipeline()
		{
			IEnumerable<IFilterProvider> filterProviders = this._configuration.Services.GetFilterProviders();
			IEnumerable<FilterInfo> source = filterProviders.SelectMany((IFilterProvider fp) => fp.GetFilters(this._configuration, this)).OrderBy((FilterInfo f) => f, FilterInfoComparer.Instance);
			source = HttpActionDescriptor.RemoveDuplicates(source.Reverse<FilterInfo>()).Reverse<FilterInfo>();
			return new Collection<FilterInfo>(source.ToList<FilterInfo>());
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000068D8 File Offset: 0x00004AD8
		private static IEnumerable<FilterInfo> RemoveDuplicates(IEnumerable<FilterInfo> filters)
		{
			HashSet<Type> visitedTypes = new HashSet<Type>();
			foreach (FilterInfo filter in filters)
			{
				object filterInstance = filter.Instance;
				Type filterInstanceType = filterInstance.GetType();
				if (!visitedTypes.Contains(filterInstanceType) || HttpActionDescriptor.AllowMultiple(filterInstance))
				{
					yield return filter;
					visitedTypes.Add(filterInstanceType);
				}
			}
			yield break;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000068F8 File Offset: 0x00004AF8
		private static bool AllowMultiple(object filterInstance)
		{
			IFilter filter = filterInstance as IFilter;
			return filter == null || filter.AllowMultiple;
		}

		// Token: 0x04000052 RID: 82
		private readonly ConcurrentDictionary<object, object> _properties = new ConcurrentDictionary<object, object>();

		// Token: 0x04000053 RID: 83
		private IActionResultConverter _converter;

		// Token: 0x04000054 RID: 84
		private readonly Lazy<Collection<FilterInfo>> _filterPipeline;

		// Token: 0x04000055 RID: 85
		private HttpConfiguration _configuration;

		// Token: 0x04000056 RID: 86
		private HttpControllerDescriptor _controllerDescriptor;

		// Token: 0x04000057 RID: 87
		private readonly Collection<HttpMethod> _supportedHttpMethods = new Collection<HttpMethod>();

		// Token: 0x04000058 RID: 88
		private HttpActionBinding _actionBinding;

		// Token: 0x04000059 RID: 89
		private static readonly ResponseMessageResultConverter _responseMessageResultConverter = new ResponseMessageResultConverter();

		// Token: 0x0400005A RID: 90
		private static readonly VoidResultConverter _voidResultConverter = new VoidResultConverter();
	}
}
