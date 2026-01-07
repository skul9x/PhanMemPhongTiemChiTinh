using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains information for the executing action.</summary>
	// Token: 0x02000018 RID: 24
	public class HttpActionContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpActionContext" /> class.</summary>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x06000093 RID: 147 RVA: 0x000047A4 File Offset: 0x000029A4
		public HttpActionContext(HttpControllerContext controllerContext, HttpActionDescriptor actionDescriptor)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			this._controllerContext = controllerContext;
			this._actionDescriptor = actionDescriptor;
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpActionContext" /> class. </summary>
		// Token: 0x06000094 RID: 148 RVA: 0x000047F7 File Offset: 0x000029F7
		public HttpActionContext()
		{
		}

		/// <summary>Gets or sets the controller context.</summary>
		/// <returns>The controller context.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004815 File Offset: 0x00002A15
		// (set) Token: 0x06000096 RID: 150 RVA: 0x0000481D File Offset: 0x00002A1D
		public HttpControllerContext ControllerContext
		{
			get
			{
				return this._controllerContext;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerContext = value;
			}
		}

		/// <summary>Gets or sets the action descriptor for the action context.</summary>
		/// <returns>The action descriptor.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000482F File Offset: 0x00002A2F
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004837 File Offset: 0x00002A37
		public HttpActionDescriptor ActionDescriptor
		{
			get
			{
				return this._actionDescriptor;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._actionDescriptor = value;
			}
		}

		/// <summary>Gets the model state dictionary for the context.</summary>
		/// <returns>The model state dictionary.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004849 File Offset: 0x00002A49
		public ModelStateDictionary ModelState
		{
			get
			{
				return this._modelState;
			}
		}

		/// <summary>Gets a list of action arguments.</summary>
		/// <returns>A list of action arguments.</returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004851 File Offset: 0x00002A51
		public Dictionary<string, object> ActionArguments
		{
			get
			{
				return this._operationArguments;
			}
		}

		/// <summary>Gets or sets the response message for the action context.</summary>
		/// <returns>The response message for the action context.</returns>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004859 File Offset: 0x00002A59
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00004861 File Offset: 0x00002A61
		public HttpResponseMessage Response { get; set; }

		/// <summary>Gets the request message for the action context.</summary>
		/// <returns>The request message for the action context.</returns>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600009D RID: 157 RVA: 0x0000486A File Offset: 0x00002A6A
		public HttpRequestMessage Request
		{
			get
			{
				if (this._controllerContext == null)
				{
					return null;
				}
				return this._controllerContext.Request;
			}
		}

		// Token: 0x0400001B RID: 27
		private readonly ModelStateDictionary _modelState = new ModelStateDictionary();

		// Token: 0x0400001C RID: 28
		private readonly Dictionary<string, object> _operationArguments = new Dictionary<string, object>();

		// Token: 0x0400001D RID: 29
		private HttpActionDescriptor _actionDescriptor;

		// Token: 0x0400001E RID: 30
		private HttpControllerContext _controllerContext;
	}
}
