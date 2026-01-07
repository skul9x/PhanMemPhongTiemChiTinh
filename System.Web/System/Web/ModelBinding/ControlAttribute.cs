using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000638 RID: 1592
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ControlAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x06004EFD RID: 20221 RVA: 0x00112A11 File Offset: 0x00110C11
		// (set) Token: 0x06004EFE RID: 20222 RVA: 0x00112A19 File Offset: 0x00110C19
		public string ControlID { get; private set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x06004EFF RID: 20223 RVA: 0x00112A22 File Offset: 0x00110C22
		// (set) Token: 0x06004F00 RID: 20224 RVA: 0x00112A2A File Offset: 0x00110C2A
		public string PropertyName { get; private set; }

		// Token: 0x06004F01 RID: 20225 RVA: 0x00112A33 File Offset: 0x00110C33
		public ControlAttribute() : this(null, null)
		{
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x00112A3D File Offset: 0x00110C3D
		public ControlAttribute(string controlID) : this(controlID, null)
		{
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x00112A47 File Offset: 0x00110C47
		public ControlAttribute(string controlID, string propertyName)
		{
			this.ControlID = controlID;
			this.PropertyName = propertyName;
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x00112A5D File Offset: 0x00110C5D
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ControlValueProvider(modelBindingExecutionContext, this.PropertyName);
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x00112A79 File Offset: 0x00110C79
		public override string GetModelName()
		{
			return this.ControlID;
		}
	}
}
