using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web.Http.Internal;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers
{
	/// <summary>Represents a validator provider for data member model.</summary>
	// Token: 0x02000104 RID: 260
	public class DataMemberModelValidatorProvider : AssociatedValidatorProvider
	{
		/// <summary>Gets the validators for the model.</summary>
		/// <returns>The validators for the model.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="validatorProviders">An enumerator of validator providers.</param>
		/// <param name="attributes">A list of attributes.</param>
		// Token: 0x06000691 RID: 1681 RVA: 0x00017DA0 File Offset: 0x00015FA0
		protected override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders, IEnumerable<Attribute> attributes)
		{
			if (metadata.ContainerType == null || string.IsNullOrEmpty(metadata.PropertyName))
			{
				return Enumerable.Empty<ModelValidator>();
			}
			if (DataMemberModelValidatorProvider.IsRequiredDataMember(metadata.ContainerType, attributes))
			{
				return new RequiredMemberModelValidator[]
				{
					new RequiredMemberModelValidator(validatorProviders)
				};
			}
			return Enumerable.Empty<ModelValidator>();
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00017DF4 File Offset: 0x00015FF4
		internal static bool IsRequiredDataMember(Type containerType, IEnumerable<Attribute> attributes)
		{
			DataMemberAttribute dataMemberAttribute = attributes.OfType<DataMemberAttribute>().FirstOrDefault<DataMemberAttribute>();
			if (dataMemberAttribute != null)
			{
				bool flag = TypeDescriptorHelper.Get(containerType).GetAttributes().OfType<DataContractAttribute>().Any<DataContractAttribute>();
				if (flag && dataMemberAttribute.IsRequired)
				{
					return true;
				}
			}
			return false;
		}
	}
}
