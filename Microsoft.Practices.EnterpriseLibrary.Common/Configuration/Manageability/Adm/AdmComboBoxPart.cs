using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000034 RID: 52
	public class AdmComboBoxPart : AdmEditTextPart
	{
		// Token: 0x0600013D RID: 317 RVA: 0x00004A14 File Offset: 0x00003A14
		internal AdmComboBoxPart(string partName, string keyName, string valueName, string defaultValue, IEnumerable<string> suggestions, int maxlen, bool required) : base(partName, keyName, valueName, defaultValue, maxlen, required)
		{
			this.suggestions = suggestions;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00004A30 File Offset: 0x00003A30
		protected override void WritePart(TextWriter writer)
		{
			base.WritePart(writer);
			writer.Write("\t\t\tSUGGESTIONS");
			foreach (string text in this.suggestions)
			{
				writer.Write(string.Format(CultureInfo.InvariantCulture, " \"{0}\"", new object[]
				{
					text
				}));
			}
			writer.Write(writer.NewLine);
			writer.WriteLine("\t\t\tEND SUGGESTIONS");
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004AC0 File Offset: 0x00003AC0
		public IEnumerable<string> Suggestions
		{
			get
			{
				return this.suggestions;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00004AC8 File Offset: 0x00003AC8
		protected override string PartTypeTemplate
		{
			get
			{
				return "\t\t\tCOMBOBOX";
			}
		}

		// Token: 0x04000058 RID: 88
		internal const string ComboBoxTemplate = "\t\t\tCOMBOBOX";

		// Token: 0x04000059 RID: 89
		internal const string SuggestionsStartTemplate = "\t\t\tSUGGESTIONS";

		// Token: 0x0400005A RID: 90
		internal const string SuggestionsEndTemplate = "\t\t\tEND SUGGESTIONS";

		// Token: 0x0400005B RID: 91
		private IEnumerable<string> suggestions;
	}
}
