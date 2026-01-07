using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000036 RID: 54
	public class AdmContentBuilder
	{
		// Token: 0x06000145 RID: 325 RVA: 0x00004B4C File Offset: 0x00003B4C
		public AdmContentBuilder() : this(new AdmContent())
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00004B59 File Offset: 0x00003B59
		protected AdmContentBuilder(AdmContent content)
		{
			this.content = content;
			this.categoriesStack = new Stack<AdmCategory>();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00004B73 File Offset: 0x00003B73
		public void AddCheckboxPart(string partName, string valueName, bool checkedByDefault)
		{
			this.AddCheckboxPart(partName, valueName, checkedByDefault, true, true);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00004B80 File Offset: 0x00003B80
		public void AddCheckboxPart(string partName, string valueName, bool checkedByDefault, bool valueForOn, bool valueForOff)
		{
			this.AddCheckboxPart(partName, null, valueName, checkedByDefault, valueForOn, valueForOff);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00004B90 File Offset: 0x00003B90
		public void AddCheckboxPart(string partName, string keyName, string valueName, bool checkedByDefault, bool valueForOn, bool valueForOff)
		{
			AdmContentBuilder.CheckPartParameters(partName, keyName, valueName);
			this.AddPart(new AdmCheckboxPart(partName, keyName, valueName, checkedByDefault, valueForOn, valueForOff));
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004BAE File Offset: 0x00003BAE
		public void AddComboBoxPart(string partName, string valueName, string defaultValue, int maxlen, bool required, params string[] suggestions)
		{
			this.AddComboBoxPart(partName, null, valueName, defaultValue, maxlen, required, suggestions);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00004BC0 File Offset: 0x00003BC0
		public void AddComboBoxPart(string partName, string keyName, string valueName, string defaultValue, int maxlen, bool required, params string[] suggestions)
		{
			maxlen = 0;
			AdmContentBuilder.CheckPartParameters(partName, keyName, valueName);
			this.CheckDefaultValue(defaultValue, maxlen, partName);
			AdmContentBuilder.CheckSuggestions(suggestions);
			this.CheckMaxlen(maxlen, partName);
			this.AddPart(new AdmComboBoxPart(partName, keyName, valueName, defaultValue, suggestions, maxlen, required));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004C09 File Offset: 0x00003C09
		public void AddDropDownListPart(string partName, string valueName, IEnumerable<AdmDropDownListItem> items, string defaultValue)
		{
			this.AddDropDownListPart(partName, null, valueName, items, defaultValue);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00004C17 File Offset: 0x00003C17
		public void AddDropDownListPart(string partName, string keyName, string valueName, IEnumerable<AdmDropDownListItem> items, string defaultValue)
		{
			AdmContentBuilder.CheckPartParameters(partName, keyName, valueName);
			this.CheckDefaultValue(defaultValue, 255, partName);
			this.AddPart(new AdmDropDownListPart(partName, keyName, valueName, items, defaultValue));
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00004C41 File Offset: 0x00003C41
		public void AddDropDownListPartForEnumeration<T>(string partName, string valueName, T defaultValue) where T : struct
		{
			this.AddDropDownListPartForEnumeration<T>(partName, null, valueName, defaultValue);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004C50 File Offset: 0x00003C50
		public void AddDropDownListPartForEnumeration<T>(string partName, string keyName, string valueName, T defaultValue) where T : struct
		{
			List<AdmDropDownListItem> list = new List<AdmDropDownListItem>();
			foreach (object obj in Enum.GetValues(typeof(T)))
			{
				T t = (T)((object)obj);
				list.Add(new AdmDropDownListItem(t.ToString(), t.ToString()));
			}
			this.AddDropDownListPart(partName, keyName, valueName, list, defaultValue.ToString());
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004CF0 File Offset: 0x00003CF0
		public void AddDropDownListPartForNamedElementCollection<T>(string partName, string valueName, NamedElementCollection<T> elements, string defaultElementName, bool allowNone) where T : NamedConfigurationElement, new()
		{
			this.AddDropDownListPartForNamedElementCollection<T>(partName, null, valueName, elements, defaultElementName, allowNone);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00004D00 File Offset: 0x00003D00
		public void AddDropDownListPartForNamedElementCollection<T>(string partName, string keyName, string valueName, NamedElementCollection<T> elements, string defaultElementName, bool allowNone) where T : NamedConfigurationElement, new()
		{
			List<AdmDropDownListItem> list = new List<AdmDropDownListItem>();
			if (allowNone)
			{
				list.Add(new AdmDropDownListItem(Resources.NoneListItem, "__none__"));
			}
			foreach (T t in elements)
			{
				list.Add(new AdmDropDownListItem(t.Name, t.Name));
			}
			this.AddDropDownListPart(partName, keyName, valueName, list, (!string.IsNullOrEmpty(defaultElementName)) ? defaultElementName : Resources.NoneListItem);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00004DA4 File Offset: 0x00003DA4
		public void AddEditTextPart(string partName, string valueName, string defaultValue, int maxlen, bool required)
		{
			this.AddEditTextPart(partName, null, valueName, defaultValue, maxlen, required);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00004DB4 File Offset: 0x00003DB4
		public void AddEditTextPart(string partName, string keyName, string valueName, string defaultValue, int maxlen, bool required)
		{
			AdmContentBuilder.CheckPartParameters(partName, keyName, valueName);
			this.CheckDefaultValue(defaultValue, maxlen, partName);
			this.CheckMaxlen(maxlen, partName);
			this.AddPart(new AdmEditTextPart(partName, keyName, valueName, defaultValue, maxlen, required));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004DE8 File Offset: 0x00003DE8
		public void AddNumericPart(string partName, string valueName, int? defaultValue)
		{
			this.AddNumericPart(partName, null, valueName, defaultValue, new int?(0), null);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00004E10 File Offset: 0x00003E10
		public void AddNumericPart(string partName, string keyName, string valueName, int? defaultValue)
		{
			this.AddNumericPart(partName, keyName, valueName, defaultValue, new int?(0), null);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004E37 File Offset: 0x00003E37
		public void AddNumericPart(string partName, string keyName, string valueName, int? defaultValue, int? minValue, int? maxValue)
		{
			AdmContentBuilder.CheckPartParameters(partName, keyName, valueName);
			this.CheckMinMaxValues(minValue, maxValue, partName);
			this.CheckDefaultNumericValue(defaultValue, minValue, maxValue, partName);
			this.AddPart(new AdmNumericPart(partName, keyName, valueName, defaultValue, minValue, maxValue));
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00004E6D File Offset: 0x00003E6D
		public void AddPart(AdmPart part)
		{
			this.CheckStartedPolicy();
			this.currentPolicy.AddPart(part);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00004E81 File Offset: 0x00003E81
		public void AddTextPart(string partName)
		{
			AdmContentBuilder.CheckPartName(partName);
			this.AddPart(new AdmTextPart(partName));
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00004E95 File Offset: 0x00003E95
		private static void CheckCategoryName(string categoryName)
		{
			AdmContentBuilder.CheckName(categoryName, "categoryName");
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00004EA2 File Offset: 0x00003EA2
		private void CheckCurrentCategory()
		{
			if (this.categoriesStack.Count == 0)
			{
				throw new InvalidOperationException(Resources.ExceptionAdmBuildingNoCurrentCategory);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00004EBC File Offset: 0x00003EBC
		private void CheckDefaultNumericValue(int? defaultValue, int? minValue, int? maxValue, string partName)
		{
			if (defaultValue != null)
			{
				if (minValue != null && defaultValue < minValue)
				{
					throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmDefaultValueBelowMinValue, new object[]
					{
						partName,
						this.currentPolicy.Name,
						defaultValue,
						minValue
					}), "defaultValue");
				}
				if (maxValue != null && defaultValue > maxValue)
				{
					throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmDefaultValueAboveMaxValue, new object[]
					{
						partName,
						this.currentPolicy.Name,
						defaultValue,
						maxValue
					}), "defaultValue");
				}
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00004FCC File Offset: 0x00003FCC
		private void CheckDefaultValue(string defaultValue, int maxlen, string partName)
		{
			if (defaultValue == null)
			{
				throw new ArgumentNullException("defaultValue");
			}
			if (!AdmContentBuilder.identifierRe.IsMatch(defaultValue))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmInvalidDefaultValue, new object[]
				{
					defaultValue
				}), "defaultValue");
			}
			if (defaultValue.Length > ((maxlen != 0) ? maxlen : 1024))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmDefaultValueLongerThanMaxlen, new object[]
				{
					partName,
					this.currentPolicy.Name,
					maxlen
				}), "defaultValue");
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000506A File Offset: 0x0000406A
		private static void CheckKeyName(string policyKey)
		{
			AdmContentBuilder.CheckKeyName(policyKey, false);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005074 File Offset: 0x00004074
		private static void CheckKeyName(string policyKey, bool keyMustBeNotNull)
		{
			if (policyKey == null)
			{
				if (keyMustBeNotNull)
				{
					throw new ArgumentNullException("policyKey");
				}
				return;
			}
			else
			{
				Match match = AdmContentBuilder.keyRe.Match(policyKey);
				if (!match.Success)
				{
					throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmInvalidCharactersInRegistryKey, new object[]
					{
						policyKey
					}), "policyKey");
				}
				for (int i = 1; i < match.Groups.Count; i++)
				{
					Group group = match.Groups[i];
					for (int j = 0; j < group.Captures.Count; j++)
					{
						string value = group.Captures[j].Value;
						if (value.Length > 255)
						{
							throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmRegistryKeyPathSegmentTooLong, new object[]
							{
								value
							}), "policyKey");
						}
					}
				}
				return;
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00005154 File Offset: 0x00004154
		private void CheckMaxlen(int maxlen, string partName)
		{
			if (maxlen < 0 || maxlen > 1024)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmInvalidMaxlen, new object[]
				{
					partName,
					this.currentPolicy.Name,
					maxlen
				}), "maxlen");
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000051AC File Offset: 0x000041AC
		private void CheckMinMaxValues(int? minValue, int? maxValue, string partName)
		{
			if (minValue != null && (minValue < 0 || minValue > 999999999))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmNumericConstraintOutsideRange, new object[]
				{
					partName,
					this.currentPolicy.Name,
					minValue
				}), "minValue");
			}
			if (maxValue != null && (maxValue < 0 || maxValue > 999999999))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmNumericConstraintOutsideRange, new object[]
				{
					partName,
					this.currentPolicy.Name,
					maxValue
				}), "maxValue");
			}
			if (minValue != null && maxValue != null && minValue.Value > maxValue.Value)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmMinValueLargerThanMaxValue, new object[]
				{
					partName,
					this.currentPolicy.Name,
					minValue,
					maxValue
				}), "maxValue");
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005324 File Offset: 0x00004324
		private static void CheckName(string name, string parameterName)
		{
			if (name == null)
			{
				throw new ArgumentNullException(parameterName);
			}
			if (name.Length == 0 || !AdmContentBuilder.identifierRe.IsMatch(name))
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmInvalidName, new object[]
				{
					name
				}), parameterName);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005372 File Offset: 0x00004372
		private void CheckNoStartedPolicy()
		{
			if (this.currentPolicy != null)
			{
				throw new InvalidOperationException(Resources.ExceptionAdmBuildingPolicyNotFinished);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005387 File Offset: 0x00004387
		private static void CheckPartName(string partName)
		{
			AdmContentBuilder.CheckName(partName, "partName");
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005394 File Offset: 0x00004394
		private static void CheckPartParameters(string partName, string keyName, string valueName)
		{
			AdmContentBuilder.CheckPartName(partName);
			AdmContentBuilder.CheckKeyName(keyName);
			AdmContentBuilder.CheckValueName(valueName);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000053A8 File Offset: 0x000043A8
		private static void CheckPolicyName(string policyName)
		{
			AdmContentBuilder.CheckName(policyName, "policyName");
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000053B5 File Offset: 0x000043B5
		private void CheckStartedPolicy()
		{
			if (this.currentPolicy == null)
			{
				throw new InvalidOperationException(Resources.ExceptionAdmBuildingNoCurrentPolicy);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000053CC File Offset: 0x000043CC
		private static void CheckSuggestions(IEnumerable<string> suggestions)
		{
			foreach (string text in suggestions)
			{
				if (!AdmContentBuilder.identifierRe.IsMatch(text))
				{
					throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmInvalidSuggestion, new object[]
					{
						text
					}), "suggestions");
				}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00005440 File Offset: 0x00004440
		private static void CheckValueName(string valueName)
		{
			AdmContentBuilder.CheckName(valueName, "valueName");
			if (valueName.Length > 255)
			{
				throw new ArgumentException(string.Format(Resources.Culture, Resources.ExceptionAdmRegistryValueNameTooLong, new object[]
				{
					valueName
				}), "valueName");
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000548C File Offset: 0x0000448C
		public void EndCategory()
		{
			this.CheckCurrentCategory();
			this.CheckNoStartedPolicy();
			AdmCategory category = this.categoriesStack.Pop();
			if (this.categoriesStack.Count == 0)
			{
				this.content.AddCategory(category);
				return;
			}
			this.categoriesStack.Peek().AddCategory(category);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000054DC File Offset: 0x000044DC
		public void EndPolicy()
		{
			this.CheckStartedPolicy();
			this.categoriesStack.Peek().AddPolicy(this.currentPolicy);
			this.currentPolicy = null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005501 File Offset: 0x00004501
		public AdmContent GetContent()
		{
			if (this.categoriesStack.Count > 0)
			{
				throw new InvalidOperationException(Resources.ExceptionAdmBuildingProcessNotFinished);
			}
			return this.content;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005522 File Offset: 0x00004522
		public void StartCategory(string categoryName)
		{
			AdmContentBuilder.CheckCategoryName(categoryName);
			this.CheckNoStartedPolicy();
			this.categoriesStack.Push(new AdmCategory(categoryName));
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005541 File Offset: 0x00004541
		public void StartPolicy(string policyName, string policyKey)
		{
			AdmContentBuilder.CheckPolicyName(policyName);
			AdmContentBuilder.CheckKeyName(policyKey, true);
			this.CheckCurrentCategory();
			this.CheckNoStartedPolicy();
			this.currentPolicy = new AdmPolicy(policyName, policyKey, "Available");
		}

		// Token: 0x0400005D RID: 93
		public const string AvailableValueName = "Available";

		// Token: 0x0400005E RID: 94
		private const int MaxNumericConstraint = 999999999;

		// Token: 0x0400005F RID: 95
		private const int MinNumericConstraint = 0;

		// Token: 0x04000060 RID: 96
		public const string NoneListItem = "__none__";

		// Token: 0x04000061 RID: 97
		private static readonly Regex identifierRe = new Regex("^[^\"]*$");

		// Token: 0x04000062 RID: 98
		private static readonly Regex keyRe = new Regex("^([^\\\"]+)(?:\\\\([^\\\"]+))*$");

		// Token: 0x04000063 RID: 99
		private readonly Stack<AdmCategory> categoriesStack;

		// Token: 0x04000064 RID: 100
		private readonly AdmContent content;

		// Token: 0x04000065 RID: 101
		private AdmPolicy currentPolicy;
	}
}
