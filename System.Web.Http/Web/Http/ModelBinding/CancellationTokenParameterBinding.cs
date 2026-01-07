using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents the binding directly to the cancellation token.</summary>
	// Token: 0x02000034 RID: 52
	public class CancellationTokenParameterBinding : HttpParameterBinding
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.CancellationTokenParameterBinding" /> class.</summary>
		/// <param name="descriptor">The binding descriptor.</param>
		// Token: 0x06000114 RID: 276 RVA: 0x00005C94 File Offset: 0x00003E94
		public CancellationTokenParameterBinding(HttpParameterDescriptor descriptor) : base(descriptor)
		{
		}

		/// <summary>Executes the binding during synchronization.</summary>
		/// <returns>The binding during synchronization.</returns>
		/// <param name="metadataProvider">The metadata provider.</param>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The notification after the cancellation of the operations.</param>
		// Token: 0x06000115 RID: 277 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			string parameterName = base.Descriptor.ParameterName;
			actionContext.ActionArguments.Add(parameterName, cancellationToken);
			return TaskHelpers.Completed();
		}
	}
}
