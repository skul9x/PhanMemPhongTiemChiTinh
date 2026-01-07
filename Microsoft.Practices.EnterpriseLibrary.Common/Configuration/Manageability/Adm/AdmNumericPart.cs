using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x0200003A RID: 58
	public class AdmNumericPart : AdmPart
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00005740 File Offset: 0x00004740
		internal AdmNumericPart(string partName, string keyName, string valueName, int? defaultValue, int? minValue, int? maxValue) : base(partName, keyName, valueName)
		{
			this.defaultValue = defaultValue;
			this.minValue = minValue;
			this.maxValue = maxValue;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00005764 File Offset: 0x00004764
		protected override void WritePart(TextWriter writer)
		{
			base.WritePart(writer);
			if (this.defaultValue != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tDEFAULT {0}", new object[]
				{
					this.defaultValue.Value
				}));
			}
			if (this.minValue != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tMIN {0}", new object[]
				{
					this.minValue.Value
				}));
			}
			if (this.maxValue != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tMAX {0}", new object[]
				{
					this.maxValue.Value
				}));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000582F File Offset: 0x0000482F
		public int? DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00005837 File Offset: 0x00004837
		public int? MaxValue
		{
			get
			{
				return this.maxValue;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000583F File Offset: 0x0000483F
		public int? MinValue
		{
			get
			{
				return this.minValue;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00005847 File Offset: 0x00004847
		protected override string PartTypeTemplate
		{
			get
			{
				return "\t\t\tNUMERIC";
			}
		}

		// Token: 0x0400006F RID: 111
		internal const string NumericTemplate = "\t\t\tNUMERIC";

		// Token: 0x04000070 RID: 112
		internal const string DefaultValueTemplate = "\t\t\tDEFAULT {0}";

		// Token: 0x04000071 RID: 113
		internal const string MinValueTemplate = "\t\t\tMIN {0}";

		// Token: 0x04000072 RID: 114
		internal const string MaxValueTemplate = "\t\t\tMAX {0}";

		// Token: 0x04000073 RID: 115
		private int? defaultValue;

		// Token: 0x04000074 RID: 116
		private int? maxValue;

		// Token: 0x04000075 RID: 117
		private int? minValue;
	}
}
