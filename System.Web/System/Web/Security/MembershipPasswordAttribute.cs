using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005C2 RID: 1474
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public class MembershipPasswordAttribute : ValidationAttribute
	{
		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06004AB6 RID: 19126 RVA: 0x000F8DD6 File Offset: 0x000F6FD6
		// (set) Token: 0x06004AB7 RID: 19127 RVA: 0x000F8DFB File Offset: 0x000F6FFB
		public int MinRequiredPasswordLength
		{
			get
			{
				if (this._minRequiredPasswordLength == null)
				{
					return Membership.Provider.MinRequiredPasswordLength;
				}
				return this._minRequiredPasswordLength.Value;
			}
			set
			{
				this._minRequiredPasswordLength = new int?(value);
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x06004AB8 RID: 19128 RVA: 0x000F8E09 File Offset: 0x000F7009
		// (set) Token: 0x06004AB9 RID: 19129 RVA: 0x000F8E2E File Offset: 0x000F702E
		public int MinRequiredNonAlphanumericCharacters
		{
			get
			{
				if (this._minRequiredNonAlphanumericCharacters == null)
				{
					return Membership.Provider.MinRequiredNonAlphanumericCharacters;
				}
				return this._minRequiredNonAlphanumericCharacters.Value;
			}
			set
			{
				this._minRequiredNonAlphanumericCharacters = new int?(value);
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x06004ABA RID: 19130 RVA: 0x000F8E3C File Offset: 0x000F703C
		// (set) Token: 0x06004ABB RID: 19131 RVA: 0x000F8E52 File Offset: 0x000F7052
		public string PasswordStrengthRegularExpression
		{
			get
			{
				return this._passwordStrengthRegularExpression ?? Membership.Provider.PasswordStrengthRegularExpression;
			}
			set
			{
				this._passwordStrengthRegularExpression = value;
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x06004ABC RID: 19132 RVA: 0x000F8E5B File Offset: 0x000F705B
		// (set) Token: 0x06004ABD RID: 19133 RVA: 0x000F8E63 File Offset: 0x000F7063
		public Type ResourceType
		{
			get
			{
				return this._resourceType;
			}
			set
			{
				if (this._resourceType != value)
				{
					this._resourceType = value;
					this._minPasswordLengthError.ResourceType = value;
					this._minNonAlphanumericCharactersError.ResourceType = value;
					this._passwordStrengthError.ResourceType = value;
				}
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x06004ABE RID: 19134 RVA: 0x000F8E9E File Offset: 0x000F709E
		// (set) Token: 0x06004ABF RID: 19135 RVA: 0x000F8EAB File Offset: 0x000F70AB
		public string MinPasswordLengthError
		{
			get
			{
				return this._minPasswordLengthError.Value;
			}
			set
			{
				if (this._minPasswordLengthError.Value != value)
				{
					this._minPasswordLengthError.Value = value;
				}
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x06004AC0 RID: 19136 RVA: 0x000F8ECC File Offset: 0x000F70CC
		// (set) Token: 0x06004AC1 RID: 19137 RVA: 0x000F8ED9 File Offset: 0x000F70D9
		public string MinNonAlphanumericCharactersError
		{
			get
			{
				return this._minNonAlphanumericCharactersError.Value;
			}
			set
			{
				if (this._minNonAlphanumericCharactersError.Value != value)
				{
					this._minNonAlphanumericCharactersError.Value = value;
				}
			}
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x06004AC2 RID: 19138 RVA: 0x000F8EFA File Offset: 0x000F70FA
		// (set) Token: 0x06004AC3 RID: 19139 RVA: 0x000F8F07 File Offset: 0x000F7107
		public string PasswordStrengthError
		{
			get
			{
				return this._passwordStrengthError.Value;
			}
			set
			{
				if (this._passwordStrengthError.Value != value)
				{
					this._passwordStrengthError.Value = value;
				}
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x06004AC4 RID: 19140 RVA: 0x000F8F28 File Offset: 0x000F7128
		// (set) Token: 0x06004AC5 RID: 19141 RVA: 0x000F8F30 File Offset: 0x000F7130
		public int? PasswordStrengthRegexTimeout { get; set; }

		// Token: 0x06004AC6 RID: 19142 RVA: 0x000F8F3C File Offset: 0x000F713C
		protected override ValidationResult IsValid(object value, ValidationContext validationContext)
		{
			string text = value as string;
			string name = (validationContext != null) ? validationContext.DisplayName : string.Empty;
			object obj;
			if (validationContext == null)
			{
				obj = null;
			}
			else
			{
				(obj = new string[1])[0] = validationContext.MemberName;
			}
			string[] memberNames = obj;
			if (string.IsNullOrEmpty(text))
			{
				return ValidationResult.Success;
			}
			if (text.Length < this.MinRequiredPasswordLength)
			{
				string errorMessageString = this.GetMinPasswordLengthError();
				return new ValidationResult(this.FormatErrorMessage(errorMessageString, name, this.MinRequiredPasswordLength), memberNames);
			}
			int num = text.Count((char c) => !char.IsLetterOrDigit(c));
			if (num < this.MinRequiredNonAlphanumericCharacters)
			{
				string errorMessageString = this.GetMinNonAlphanumericCharactersError();
				return new ValidationResult(this.FormatErrorMessage(errorMessageString, name, this.MinRequiredNonAlphanumericCharacters), memberNames);
			}
			string passwordStrengthRegularExpression = this.PasswordStrengthRegularExpression;
			if (passwordStrengthRegularExpression != null)
			{
				Regex regex;
				try
				{
					regex = RegexUtil.CreateRegex(passwordStrengthRegularExpression, RegexOptions.None, this.PasswordStrengthRegexTimeout);
				}
				catch (ArgumentException innerException)
				{
					throw new InvalidOperationException(SR.GetString("MembershipPasswordAttribute_InvalidRegularExpression"), innerException);
				}
				if (!regex.IsMatch(text))
				{
					string errorMessageString = this.GetPasswordStrengthError();
					return new ValidationResult(this.FormatErrorMessage(errorMessageString, name, string.Empty), memberNames);
				}
			}
			return ValidationResult.Success;
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x000F9074 File Offset: 0x000F7274
		public override string FormatErrorMessage(string name)
		{
			return this.FormatErrorMessage(base.ErrorMessageString, name, string.Empty);
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x000F9088 File Offset: 0x000F7288
		private string GetMinPasswordLengthError()
		{
			return this._minPasswordLengthError.GetLocalizableValue() ?? SR.GetString("MembershipPasswordAttribute_InvalidPasswordLength");
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x000F90A3 File Offset: 0x000F72A3
		private string GetMinNonAlphanumericCharactersError()
		{
			return this._minNonAlphanumericCharactersError.GetLocalizableValue() ?? SR.GetString("MembershipPasswordAttribute_InvalidPasswordNonAlphanumericCharacters");
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x000F90BE File Offset: 0x000F72BE
		private string GetPasswordStrengthError()
		{
			return this._passwordStrengthError.GetLocalizableValue() ?? SR.GetString("MembershipPasswordAttribute_InvalidPasswordStrength");
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x000F90D9 File Offset: 0x000F72D9
		private string FormatErrorMessage(string errorMessageString, string name, object additionalArgument)
		{
			return string.Format(CultureInfo.CurrentCulture, errorMessageString, new object[]
			{
				name,
				additionalArgument
			});
		}

		// Token: 0x0400281B RID: 10267
		private int? _minRequiredPasswordLength;

		// Token: 0x0400281C RID: 10268
		private int? _minRequiredNonAlphanumericCharacters;

		// Token: 0x0400281D RID: 10269
		private string _passwordStrengthRegularExpression;

		// Token: 0x0400281E RID: 10270
		private Type _resourceType;

		// Token: 0x0400281F RID: 10271
		private LocalizableString _minPasswordLengthError = new LocalizableString("MinPasswordLengthError");

		// Token: 0x04002820 RID: 10272
		private LocalizableString _minNonAlphanumericCharactersError = new LocalizableString("MinNonAlphanumericCharactersError");

		// Token: 0x04002821 RID: 10273
		private LocalizableString _passwordStrengthError = new LocalizableString("PasswordStrengthError");
	}
}
