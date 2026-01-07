using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Web.Globalization;
using System.Web.Util;

namespace System.Web.ModelBinding
{
	// Token: 0x02000645 RID: 1605
	public class DataAnnotationsModelValidator : ModelValidator
	{
		// Token: 0x06004F5A RID: 20314 RVA: 0x0011373B File Offset: 0x0011193B
		public DataAnnotationsModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute) : base(metadata, context)
		{
			if (attribute == null)
			{
				throw new ArgumentNullException("attribute");
			}
			this.Attribute = attribute;
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06004F5B RID: 20315 RVA: 0x0011375A File Offset: 0x0011195A
		// (set) Token: 0x06004F5C RID: 20316 RVA: 0x00113762 File Offset: 0x00111962
		protected internal ValidationAttribute Attribute { get; private set; }

		// Token: 0x170016EA RID: 5866
		// (get) Token: 0x06004F5D RID: 20317 RVA: 0x0011376C File Offset: 0x0011196C
		protected internal string ErrorMessage
		{
			get
			{
				if (this.UseStringLocalizerProvider)
				{
					string localizedString = this.GetLocalizedString(this.Attribute.ErrorMessage, new object[0]);
					return localizedString ?? this.Attribute.FormatErrorMessage(base.Metadata.GetDisplayName());
				}
				return this.Attribute.FormatErrorMessage(base.Metadata.GetDisplayName());
			}
		}

		// Token: 0x06004F5E RID: 20318 RVA: 0x001137CB File Offset: 0x001119CB
		protected string GetLocalizedString(string name, params object[] arguments)
		{
			if (StringLocalizerProviders.DataAnnotationStringLocalizerProvider != null)
			{
				return StringLocalizerProviders.DataAnnotationStringLocalizerProvider.GetLocalizedString(Thread.CurrentThread.CurrentUICulture, name, arguments);
			}
			return null;
		}

		// Token: 0x170016EB RID: 5867
		// (get) Token: 0x06004F5F RID: 20319 RVA: 0x001137EC File Offset: 0x001119EC
		public override bool IsRequired
		{
			get
			{
				return this.Attribute is RequiredAttribute;
			}
		}

		// Token: 0x06004F60 RID: 20320 RVA: 0x001137FC File Offset: 0x001119FC
		internal static ModelValidator Create(ModelMetadata metadata, ModelBindingExecutionContext context, ValidationAttribute attribute)
		{
			return new DataAnnotationsModelValidator(metadata, context, attribute);
		}

		// Token: 0x06004F61 RID: 20321 RVA: 0x00113806 File Offset: 0x00111A06
		public override IEnumerable<ModelValidationResult> Validate(object container)
		{
			ValidationContext validationContext = new ValidationContext(container ?? base.Metadata.Model, null, null);
			validationContext.DisplayName = base.Metadata.GetDisplayName();
			string memberName = null;
			if (AppSettings.GetValidationMemberName)
			{
				memberName = (base.Metadata.PropertyName ?? base.Metadata.ModelType.Name);
				validationContext.MemberName = memberName;
			}
			ValidationResult validationResult = this.Attribute.GetValidationResult(base.Metadata.Model, validationContext);
			if (validationResult != ValidationResult.Success)
			{
				yield return new ModelValidationResult
				{
					Message = this.GetValidationErrorMessage(validationResult),
					MemberName = DataAnnotationsModelValidator.GetValidationErrorMemberName(validationResult, memberName)
				};
			}
			yield break;
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x0011381D File Offset: 0x00111A1D
		protected virtual string GetLocalizedErrorMessage(string errorMessage)
		{
			return this.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName()
			});
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x0011383C File Offset: 0x00111A3C
		private string GetValidationErrorMessage(ValidationResult result)
		{
			string text;
			if (this.UseStringLocalizerProvider)
			{
				text = this.GetLocalizedErrorMessage(this.Attribute.ErrorMessage);
				text = (text ?? result.ErrorMessage);
			}
			else
			{
				text = result.ErrorMessage;
			}
			return text;
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x0011387C File Offset: 0x00111A7C
		private static string GetValidationErrorMemberName(ValidationResult result, string memberName)
		{
			string text = null;
			if (AppSettings.GetValidationMemberName)
			{
				text = result.MemberNames.FirstOrDefault<string>();
				if (string.Equals(text, memberName, StringComparison.Ordinal))
				{
					text = null;
				}
			}
			return text;
		}

		// Token: 0x170016EC RID: 5868
		// (get) Token: 0x06004F65 RID: 20325 RVA: 0x001138AB File Offset: 0x00111AAB
		private bool UseStringLocalizerProvider
		{
			get
			{
				return !string.IsNullOrEmpty(this.Attribute.ErrorMessage) && string.IsNullOrEmpty(this.Attribute.ErrorMessageResourceName) && this.Attribute.ErrorMessageResourceType == null;
			}
		}
	}
}
