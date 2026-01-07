using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers
{
	/// <summary> Describes how a parameter is bound. The binding should be static (based purely on the descriptor) and  can be shared across requests.  </summary>
	// Token: 0x02000032 RID: 50
	public abstract class HttpParameterBinding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> class.</summary>
		/// <param name="descriptor">An <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> that describes the parameters.</param>
		// Token: 0x06000103 RID: 259 RVA: 0x00005A20 File Offset: 0x00003C20
		protected HttpParameterBinding(HttpParameterDescriptor descriptor)
		{
			if (descriptor == null)
			{
				throw Error.ArgumentNull("descriptor");
			}
			this._descriptor = descriptor;
		}

		/// <summary>Returns a value indicating whether this <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> instance will read the entity body of the HTTP message.</summary>
		/// <returns>true if this <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" /> will read the entity body; otherwise, false.</returns>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005A3D File Offset: 0x00003C3D
		public virtual bool WillReadBody
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the binding was successful.</summary>
		/// <returns>true if the binding was successful; otherwise, false.</returns>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005A40 File Offset: 0x00003C40
		public bool IsValid
		{
			get
			{
				return this.ErrorMessage == null;
			}
		}

		/// <summary>If the binding is invalid, gets an error message that describes the binding error.</summary>
		/// <returns>An error message. If the binding was successful, the value is null.</returns>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005A4B File Offset: 0x00003C4B
		public virtual string ErrorMessage
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> that was used to initialize this instance.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" /> instance.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00005A4E File Offset: 0x00003C4E
		public HttpParameterDescriptor Descriptor
		{
			get
			{
				return this._descriptor;
			}
		}

		/// <summary>Asynchronously executes the binding for the given request.</summary>
		/// <returns>A task object representing the asynchronous operation.</returns>
		/// <param name="metadataProvider">Metadata provider to use for validation.</param>
		/// <param name="actionContext">The action context for the binding. The action context contains the parameter dictionary that will get populated with the parameter.</param>
		/// <param name="cancellationToken">Cancellation token for cancelling the binding operation.</param>
		// Token: 0x06000108 RID: 264
		public abstract Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken);

		/// <summary> Gets the parameter value from argument dictionary of the action context.</summary>
		/// <returns>The value for this parameter in the given action context, or null if the parameter has not yet been set.</returns>
		/// <param name="actionContext">The action context.</param>
		// Token: 0x06000109 RID: 265 RVA: 0x00005A58 File Offset: 0x00003C58
		protected object GetValue(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			object result;
			actionContext.ActionArguments.TryGetValue(this.Descriptor.ParameterName, out result);
			return result;
		}

		/// <summary>Sets the result of this parameter binding in the argument dictionary of the action context.  </summary>
		/// <param name="actionContext">The action context.</param>
		/// <param name="value">The parameter value.</param>
		// Token: 0x0600010A RID: 266 RVA: 0x00005A8D File Offset: 0x00003C8D
		protected void SetValue(HttpActionContext actionContext, object value)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			actionContext.ActionArguments[this.Descriptor.ParameterName] = value;
		}

		// Token: 0x0400004A RID: 74
		private readonly HttpParameterDescriptor _descriptor;
	}
}
