using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000688 RID: 1672
	public class ModelBindingExecutionContext
	{
		// Token: 0x060050FC RID: 20732 RVA: 0x00117021 File Offset: 0x00115221
		public ModelBindingExecutionContext(HttpContextBase httpContext, ModelStateDictionary modelState)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (modelState == null)
			{
				throw new ArgumentNullException("modelState");
			}
			this._httpContext = httpContext;
			this._modelState = modelState;
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x0011705E File Offset: 0x0011525E
		public virtual HttpContextBase HttpContext
		{
			get
			{
				return this._httpContext;
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x060050FE RID: 20734 RVA: 0x00117066 File Offset: 0x00115266
		public virtual ModelStateDictionary ModelState
		{
			get
			{
				return this._modelState;
			}
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x0011706E File Offset: 0x0011526E
		public virtual void PublishService<TService>(TService service)
		{
			this._services[typeof(TService)] = service;
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x0011708B File Offset: 0x0011528B
		public virtual TService GetService<TService>()
		{
			return (TService)((object)this._services[typeof(TService)]);
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x001170A8 File Offset: 0x001152A8
		public virtual TService TryGetService<TService>()
		{
			if (this._services.ContainsKey(typeof(TService)))
			{
				return (TService)((object)this._services[typeof(TService)]);
			}
			return default(TService);
		}

		// Token: 0x04002ADA RID: 10970
		private Dictionary<Type, object> _services = new Dictionary<Type, object>();

		// Token: 0x04002ADB RID: 10971
		private HttpContextBase _httpContext;

		// Token: 0x04002ADC RID: 10972
		private ModelStateDictionary _modelState;
	}
}
