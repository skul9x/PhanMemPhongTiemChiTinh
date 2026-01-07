using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200004B RID: 75
	public abstract class CustomProviderDataManageabilityProvider<T> : ConfigurationElementManageabilityProviderBase<T> where T : NameTypeConfigurationElement, ICustomProviderData
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x000065E0 File Offset: 0x000055E0
		protected CustomProviderDataManageabilityProvider(string policyTemplate)
		{
			this.policyTemplate = policyTemplate;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000065EF File Offset: 0x000055EF
		protected override string ElementPolicyNameTemplate
		{
			get
			{
				return this.policyTemplate;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000065F8 File Offset: 0x000055F8
		protected override void AddElementAdministrativeTemplateParts(AdmContentBuilder contentBuilder, T configurationObject, IConfigurationSource configurationSource, string elementPolicyKeyName)
		{
			contentBuilder.AddEditTextPart(Resources.CustomProviderTypePartName, "type", configurationObject.Type.AssemblyQualifiedName, 1024, true);
			contentBuilder.AddEditTextPart(Resources.CustomProviderAttributesPartName, "attributes", CustomProviderDataManageabilityProvider<T>.GenerateAttributesString(configurationObject.Attributes), 1024, false);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00006658 File Offset: 0x00005658
		protected static string GenerateAttributesString(NameValueCollection attributes)
		{
			KeyValuePairEncoder keyValuePairEncoder = new KeyValuePairEncoder();
			foreach (string text in attributes.AllKeys)
			{
				keyValuePairEncoder.AppendKeyValuePair(text, attributes[text]);
			}
			return keyValuePairEncoder.GetEncodedKeyValuePairs();
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00006698 File Offset: 0x00005698
		protected override void OverrideWithGroupPolicies(T configurationObject, IRegistryKey policyKey)
		{
			Type typeValue = policyKey.GetTypeValue("type");
			string stringValue = policyKey.GetStringValue("attributes");
			configurationObject.Type = typeValue;
			configurationObject.Attributes.Clear();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			KeyValuePairParser.ExtractKeyValueEntries(stringValue, dictionary);
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				configurationObject.Attributes.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}

		// Token: 0x0400009B RID: 155
		public const string AttributesPropertyName = "attributes";

		// Token: 0x0400009C RID: 156
		public const string ProviderTypePropertyName = "type";

		// Token: 0x0400009D RID: 157
		private readonly string policyTemplate;
	}
}
