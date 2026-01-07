using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000033 RID: 51
	public class AdmEditTextPart : AdmPart
	{
		// Token: 0x06000137 RID: 311 RVA: 0x00004948 File Offset: 0x00003948
		protected internal AdmEditTextPart(string partName, string keyName, string valueName, string defaultValue, int maxlen, bool required) : base(partName, keyName, valueName)
		{
			this.defaultValue = defaultValue;
			this.maxlen = maxlen;
			this.required = required;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000496C File Offset: 0x0000396C
		protected override void WritePart(TextWriter writer)
		{
			base.WritePart(writer);
			if (this.maxlen > 0)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tMAXLEN {0}", new object[]
				{
					this.maxlen
				}));
			}
			if (this.required)
			{
				writer.WriteLine("\t\t\tREQUIRED");
			}
			if (this.defaultValue != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tDEFAULT \"{0}\"", new object[]
				{
					this.defaultValue
				}));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000049F5 File Offset: 0x000039F5
		public string DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000049FD File Offset: 0x000039FD
		public int Maxlen
		{
			get
			{
				return this.maxlen;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004A05 File Offset: 0x00003A05
		public bool Required
		{
			get
			{
				return this.required;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00004A0D File Offset: 0x00003A0D
		protected override string PartTypeTemplate
		{
			get
			{
				return "\t\t\tEDITTEXT";
			}
		}

		// Token: 0x04000051 RID: 81
		internal const string EditTextTemplate = "\t\t\tEDITTEXT";

		// Token: 0x04000052 RID: 82
		internal const string DefaultValueTemplate = "\t\t\tDEFAULT \"{0}\"";

		// Token: 0x04000053 RID: 83
		internal const string MaxLengthTemplate = "\t\t\tMAXLEN {0}";

		// Token: 0x04000054 RID: 84
		internal const string RequiredTemplate = "\t\t\tREQUIRED";

		// Token: 0x04000055 RID: 85
		private string defaultValue;

		// Token: 0x04000056 RID: 86
		private int maxlen;

		// Token: 0x04000057 RID: 87
		private bool required;
	}
}
